using System;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HearthstoneClone.Cards;
using HearthstoneClone.Core;
using HearthstoneClone.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;

public static class VerifyNativeHandOutlines
{
    const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    static async Task Until(Func<bool> condition, int timeout, string message)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            if (!EditorApplication.isPlaying) throw new Exception("Play mode stopped: " + message);
            if (timer.ElapsedMilliseconds > timeout) throw new Exception(message);
            await Task.Delay(20);
        }
    }

    static async Task Frame()
    {
        int frame = Time.frameCount;
        await Until(() => Time.frameCount != frame, 90000, "Editor did not advance a hand-highlight frame");
        Canvas.ForceUpdateCanvases();
    }

    static async Task RefreshFrame(EffectTester game)
    { Refresh(game); await Frame(); }

    static void Refresh(EffectTester game)
    {
        typeof(EffectTester).GetMethod("RefreshAll", Private).Invoke(game, null);
    }

    static NativeHandCardPresentation HandCard(Transform hand, CardData card)
    {
        return hand.GetComponentsInChildren<CardView>()
            .Single(view => view.Card.Data == card).GetComponent<NativeHandCardPresentation>();
    }

    static bool Hidden(NativeHandCardPresentation style)
    {
        return !style.minionOutline.enabled && !style.spellOutline.enabled;
    }

    static Vector2[] sourceUv,sourceRadial;
    static Color[] sourceColors;
    static int[] sourceTriangles;
    static void CacheSourceInputs()
    {
        // Independent source-byte extraction retains channels even when Unity's
        // original dummy-shader renderer releases unused CPU vertex streams.
        var plane=JObject.Parse(File.ReadAllText("Assets/_Project/Art/NativeHighlights/SourceConfiguration.json"))["plane"];
        sourceUv=plane["uv0"].Select(v=>new Vector2((float)v[0],(float)v[1])).ToArray();
        sourceRadial=plane["uv1"].Select(v=>new Vector2((float)v[0],(float)v[1])).ToArray();
        sourceColors=plane["colorsBytes"].Select(v=>(Color)new Color32((byte)v[0],(byte)v[1],(byte)v[2],(byte)v[3])).ToArray();
        sourceTriangles=plane["indices"].Select(v=>(int)v).ToArray();
        Check(sourceUv.Length==32&&sourceRadial.Length==32&&sourceColors.Length==32,"Original source inputs unavailable");
    }
    static void OriginalGraphic(Graphic outline, string textureName)
    {
        var image = outline as NativeHandHighlightGraphic;
        Check(image != null && image.definition != null && image.definition.paint != null && image.definition.paint.name == textureName,
            "Ready outline is missing its original card silhouette");
        Check(!outline.raycastTarget && image.maskable,
            "Ready outline intercepts input or bypasses UI clipping");
        var source = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/RecoveredInterface/AssetBundles/essential_base_global-mesh-0.unity3d/pPlane2.asset");
        Check(source != null && image.definition.points.Length == 32 && source.vertexCount == 32 && image.definition.triangles.Length == 111,
            "Hand highlight lost its original 32-vertex/111-index source plane");
        Check(image.definition.uv.Length==32 && image.definition.secondaryUV.Length==32 && image.sourceColors.Length==32 && sourceUv.Length==32 && sourceRadial.Length==32 && sourceColors.Length==32,
            "Highlight input lengths: graphicUV="+image.definition.uv.Length+", graphicRadial="+image.definition.secondaryUV.Length+", graphicColors="+image.sourceColors.Length+", sourceUV="+sourceUv.Length+", sourceRadial="+sourceRadial.Length+", sourceColors="+sourceColors.Length);
        float uvError=image.definition.uv.Select((v,i)=>Vector2.Distance(v,sourceUv[i])).Max();
        float radialError=image.definition.secondaryUV.Select((v,i)=>Vector2.Distance(v,sourceRadial[i])).Max();
        float colorError=image.sourceColors.Select((v,i)=>((Vector4)v-(Vector4)sourceColors[i]).magnitude).Max();
        Check(image.definition.triangles.SequenceEqual(sourceTriangles) && uvError<.000001f && radialError<.000001f && colorError<.000001f,
            "Hand highlight changed source winding/UV/color: planar="+uvError+", radial="+radialError+", color="+colorError);
        Check(image.sourceColors.Any(c => c.r < .5f) && image.sourceColors.Any(c => c.r > .5f) &&
            image.definition.secondaryUV.Any(uv => uv.x < 0 || uv.x > 1),
            "Hand highlight no longer carries the authored red flare weights/radial seam");
        var original = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/NativeMinions/HighlightGreenInPlay.mat");
        // These four source constants equal the hand GenFX_HighlightGreen values.
        // Shader vectors retain the raw source values without Color gamma upload.
        Check(image.material.shader.isSupported &&
            image.material.GetVector("_Color") == (Vector4)SourceMaterialProperties.Color(original, "_Color") &&
            image.material.GetVector("_HiColor") == (Vector4)SourceMaterialProperties.Color(original, "_HiColor") &&
            Mathf.Approximately(image.material.GetFloat("_Intensity"), SourceMaterialProperties.Float(original, "_Intensity")),
            "Source highlight material is missing its original green parameters");
    }

    static void RenderedGraphic(Graphic outline)
    {
        var image = (NativeHandHighlightGraphic)outline;
        // Unity6.6 returns CanvasRenderer's owned mesh; never destroy it.
        var mesh = image.canvasRenderer.GetMesh();
        Check(mesh != null, "CanvasRenderer has no rendered highlight mesh");
        {
            var uv0 = new List<Vector4>(); var uv1 = new List<Vector4>();
            mesh.GetUVs(0, uv0); mesh.GetUVs(1, uv1);
            Check(mesh.vertexCount == 32 && mesh.triangles.SequenceEqual(image.definition.triangles) && uv0.Count == 32 && uv1.Count == 32,
                "Rendered hand highlight dropped original geometry or a UV channel");
            var colors = mesh.colors;
            Check(colors.Length == 32 && image.SourceSeed >= 0 && image.SourceSeed <= 1,
                "Rendered hand highlight lost vertex colors or source actor seed");
            for (int i = 0; i < 32; i++)
            {
                Check(Vector2.Distance(uv0[i], image.definition.uv[i]) < .000001f &&
                    Vector2.Distance(uv1[i], image.definition.secondaryUV[i]) < .000001f &&
                    Mathf.Abs(uv1[i].z - image.SourceSeed) < .000001f,
                    "Rendered hand highlight changed planar/radial coordinates or actor seed at vertex " + i);
                var expected = image.sourceColors[i] * image.color;
                Check(Mathf.Abs(colors[i].r - expected.r) < .004f && Mathf.Abs(colors[i].g - expected.g) < .004f &&
                    Mathf.Abs(colors[i].b - expected.b) < .004f && Mathf.Abs(colors[i].a - expected.a) < .004f,
                    "Rendered hand highlight changed original vertex RGBA at vertex " + i);
            }
            Check((image.canvas.additionalShaderChannels & AdditionalCanvasShaderChannels.TexCoord1) != 0,
                "Canvas strips original hand-highlight radial coordinates");
        }
    }

    static async Task CheckHints(EffectTester game, PlayerHand hand, Transform panel, CardData minion)
    {
        var owner = hand.CorePlayer;
        var enemy = game.opponentFaceView.Player;
        var button = game.endTurnButton.GetComponent<NativeTurnButtonPresentation>();
        var cone = game.Database.BySourceId("EX1_275");
        var sweep = game.Database.BySourceId("CS2_025");
        owner.BoardMinions.Clear();
        enemy.BoardMinions.Clear();
        owner.CurrentMana = 3;
        owner.HasUsedHeroPowerThisTurn = true;

        async Task Expect(CardData card, bool outlined, bool canAct, string reason)
        {
            if (hand.Hand.Count != 1 || hand.Hand[0].Data != card)
            {
                hand.Hand.Clear();
                hand.AddCardToHand(card);
            }
            await RefreshFrame(game);
            await Frame();
            var style = HandCard(panel, card);
            Check(Hidden(style) == !outlined && game.HasVisibleActions == canAct &&
                (button.paintRenderer.material.mainTextureOffset.y > .49f) == !canAct,
                $"Hint mismatch for {reason}: outline={!Hidden(style)}, actions={game.HasVisibleActions}, atlas={button.paintRenderer.material.mainTextureOffset}");
        }

        await Expect(cone, false, false, "no minion and power spent");
        var cached = HandCard(panel, cone);
        owner.HasUsedHeroPowerThisTurn = false;
        await Expect(cone, false, true, "power only");
        owner.HasUsedHeroPowerThisTurn = true;
        enemy.BoardMinions.Add(new Minion("Target", 1, 1, false, minion.artwork));
        await Expect(cone, true, true, "enemy target");
        Check(HandCard(panel, cone) == cached, "Target change replaced the same card view");
        enemy.BoardMinions.Clear();
        await Expect(cone, false, false, "last target removed");
        await Expect(sweep, true, true, "legal empty-board sweep");
        owner.CurrentMana = 10;
        for (int i = 0; i < 7; i++)
            owner.BoardMinions.Add(new Minion("Occupied", 1, 3, false, minion.artwork));
        await Expect(minion, false, false, "full board with sleeping minions");
        owner.BoardMinions[0].ResetForNewTurn();
        await Expect(minion, false, true, "ready attack only");
        owner.BoardMinions[0].Freeze();
        await Expect(minion, false, false, "last attacker frozen");
        owner.BoardMinions.RemoveAt(6);
        await Expect(minion, true, true, "board space restored");
        owner.BoardMinions.Clear();
    }

    public static async Task<string> Main()
    {
        Check(EditorApplication.isPlaying && Mathf.Abs(Time.timeScale - 1) < .00001f, "Play with normal timeScale1 required");
        var game = UnityEngine.Object.FindAnyObjectByType<EffectTester>();
        bool previousManual = game.manualControlMode;
        var previousStarter = game.startingPlayer;
        var previousRandom = UnityEngine.Random.state;
        try
        {
            game.manualControlMode = true; game.startingPlayer = StartingPlayerSelection.PlayerOne;
            CacheSourceInputs();
            await MatchReadiness.Begin(game);

            var owner = game.faceView.Player;
            var hand = (PlayerHand)typeof(EffectTester).GetField("playerOneHand", Private).GetValue(game);
            var minion = game.cardPool.First(card => card.cardType == CardType.Minion && card.manaCost > 0);
            var spell = game.Database.BySourceId("CS2_029");
            hand.Hand.Clear();
            hand.AddCardToHand(minion);
            hand.AddCardToHand(spell);
            owner.CurrentMana = 0;
            await RefreshFrame(game);

            var minionStyle = HandCard(game.handDisplay.handPanel, minion);
            var spellStyle = HandCard(game.handDisplay.handPanel, spell);
            Check(minionStyle != null && spellStyle != null, "Hand outline presenters were not installed");
            OriginalGraphic(minionStyle.minionOutline, "Card_InHand_Ally_Silhouette");
            OriginalGraphic(spellStyle.spellOutline, "Card_Inhand_Ability_Silhouette");
            Check(Hidden(minionStyle) && Hidden(spellStyle), "Unaffordable cards have a ready outline");

            owner.CurrentMana = 10;
            await RefreshFrame(game);
            minionStyle = HandCard(game.handDisplay.handPanel, minion);
            spellStyle = HandCard(game.handDisplay.handPanel, spell);
            Check(minionStyle.minionOutline.enabled && !minionStyle.spellOutline.enabled,
                "Affordable minion does not use its original silhouette");
            Check(spellStyle.spellOutline.enabled && !spellStyle.minionOutline.enabled,
                "Affordable spell does not use its original silhouette");
            RenderedGraphic(minionStyle.minionOutline); RenderedGraphic(spellStyle.spellOutline);
            var graphic = (NativeHandHighlightGraphic)minionStyle.minionOutline;
            float seed = graphic.SourceSeed; var shared = graphic.material;
            graphic.enabled = false; graphic.enabled = true; await Frame();
            Check(graphic.SourceSeed == seed && graphic.material == shared,
                "Readiness enable cycle changed actor seed or allocated a material");
            RenderedGraphic(graphic);

            owner.BoardMinions.Clear();
            for (int i = 0; i < 7; i++)
                owner.BoardMinions.Add(new Minion("Full-board outline fixture " + i, 1, 1, false, minion.artwork));
            await RefreshFrame(game);
            minionStyle = HandCard(game.handDisplay.handPanel, minion);
            spellStyle = HandCard(game.handDisplay.handPanel, spell);
            Check(Hidden(minionStyle) && spellStyle.spellOutline.enabled,
                "Full board did not suppress only the unplayable minion outline");

            var spellView = spellStyle.GetComponent<CardView>();
            var pointer = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                position = spellView.transform.position
            };
            spellView.OnBeginDrag(pointer);
            await Frame();
            var ghosts = spellView.GetComponentInParent<Canvas>().rootCanvas
                .GetComponentsInChildren<NativeHandCardPresentation>()
                .Where(style => style.name.EndsWith("(DragGhost)")).ToArray();
            Check(ghosts.Length == 1 && ghosts.All(Hidden), "Drag ghost retained a hand-ready outline");
            spellView.OnEndDrag(new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                position = Vector2.zero
            });
            await Frame();

            await CheckHints(game, hand, game.handDisplay.handPanel, minion);
            await MatchReadiness.EndTurnReady(game);
            game.endTurnButton.onClick.Invoke();
            await Until(() => game.TimedTurnNumber == 2 && !game.opponentHandDisplay.drawPresentation.IsBusy,
                90000, "Manual second-side turn/draw did not settle");
            await MatchReadiness.EndTurnReady(game);
            var second = (PlayerHand)typeof(EffectTester).GetField("playerTwoHand", Private).GetValue(game);
            second.Hand.Clear();
            second.AddCardToHand(spell);
            second.CorePlayer.HasUsedHeroPowerThisTurn = true;
            second.CorePlayer.CurrentMana = 0;
            await RefreshFrame(game);
            var turn = game.endTurnButton.GetComponent<NativeTurnButtonPresentation>();
            Check(!game.HasVisibleActions && turn.paintRenderer.material.mainTextureOffset.y > .49f,
                "Manual Player Two inherited Player One's actions");
            second.CorePlayer.CurrentMana = spell.manaCost;
            await Frame();
            Check(game.HasVisibleActions && turn.paintRenderer.material.mainTextureOffset.y == 0 &&
                HandCard(game.opponentHandDisplay.handPanel, spell).spellOutline.enabled,
                "Manual Player Two did not regain a legal hint");
            Check(game.handDisplay.handPanel.GetComponentsInChildren<NativeHandCardPresentation>().All(Hidden),
                "Inactive player's cards retained ready outlines");
            game.manualControlMode = false;
            await RefreshFrame(game);
            Check(game.opponentHandDisplay.handPanel.GetComponentsInChildren<NativeHandCardPresentation>().All(Hidden),
                "Concealed opponent cards retained ready outlines");

            await MatchReadiness.Open(game);
            Check(!game.HasVisibleActions && game.mulliganPanel.GetComponentsInChildren<NativeHandCardPresentation>().All(Hidden),
                "Mulligan choices have hand-ready outlines");
            await MatchReadiness.ReturnToMenu(game);
            game.frontEnd.chooseDeckButton.onClick.Invoke();
            await Until(() => game.frontEnd.deckScreen.activeInHierarchy && game.frontEnd.collectionGrid.childCount > 0,
                30000, "Collection did not open");
            await Frame();
            Check(game.frontEnd.collectionGrid.GetComponentsInChildren<NativeHandCardPresentation>().All(Hidden),
                "Deck collection cards have hand-ready outlines");
            await MatchReadiness.ReturnToMenu(game);
            return "Hand geometry and material, card and End Turn hints for both seats, targeting, empty sweep, board space, attack, power, drag ghost, mulligan and collection suppression passed.";
        }
        finally
        {
            if (EditorApplication.isPlaying && game != null)
            {
                game.manualControlMode = previousManual; game.startingPlayer = previousStarter;
                UnityEngine.Random.state = previousRandom;
                if (game.frontEnd != null) game.frontEnd.ShowMenu();
            }
        }
    }
}
