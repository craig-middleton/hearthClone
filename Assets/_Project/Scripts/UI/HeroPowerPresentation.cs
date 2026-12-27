using UnityEngine;
using UnityEngine.UI;
using HearthstoneClone.Core;

namespace HearthstoneClone.UI
{
    // Reuse the authored portrait and power paint. The mask, rig, motion and
    // clickable area stay with the seat. Never mutate a shared material.
    internal sealed class HeroAppearance
    {
        private readonly Sprite portrait, artwork;
        private readonly Material[] materials;

        public HeroAppearance(FaceView face, Button button)
        {
            if (face != null && face.avatarImage != null) portrait = face.avatarImage.sprite;
            var power = button != null ? button.GetComponent<HeroPowerPresentation>() : null;
            if (power != null && power.artwork != null) artwork = power.artwork.sprite;
            var mesh = PowerMesh(power);
            if (mesh != null) materials = mesh.sharedMaterials;
        }

        private static MeshRenderer PowerMesh(HeroPowerPresentation power)
        {
            if (power == null || power.native == null || power.native.actor == null) return null;
            foreach (var mesh in power.native.actor.GetComponentsInChildren<MeshRenderer>(true))
                if (mesh.name == "Mesh") return mesh;
            return null;
        }

        public void Apply(FaceView face, Button button)
        {
            if (portrait != null && face != null && face.avatarImage != null) face.avatarImage.sprite = portrait;
            var power = button != null ? button.GetComponent<HeroPowerPresentation>() : null;
            if (artwork != null && power != null && power.artwork != null) power.artwork.sprite = artwork;
            var mesh = PowerMesh(power);
            if (mesh != null && materials != null) mesh.sharedMaterials = materials;
        }
    }

    /// <summary>Reflects the existing power's state without changing its rules or input.</summary>
    public class HeroPowerPresentation : MonoBehaviour
    {
        public NativeHeroPowerPresentation native;
        public Image artwork;
        public Image usedBack;
        public GameObject readyGlow;
        private Player player;
        private bool available = true;

        public void SetPlayer(Player actingPlayer) => player = actingPlayer;
        public void SetPlayer(Player owner,bool canUse) {player=owner;available=canUse;}

        void LateUpdate()
        {
            if (player == null) return;
            if(native!=null){native.SetPlayer(player,available);return;}
            bool used = player.HasUsedHeroPowerThisTurn;
            if (artwork != null)
            {
                artwork.enabled = !used;
                artwork.color = player.CurrentMana >= HeroPower.Cost ? Color.white : new Color(.7f, .7f, .7f);
            }
            if (usedBack != null) usedBack.enabled = used;
            if (readyGlow != null) readyGlow.SetActive(available && !used && player.CurrentMana >= HeroPower.Cost);
        }
    }
}
