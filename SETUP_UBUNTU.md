# HearthClone setup on Ubuntu 26.10

Use **Unity 6.7 (6000.7.1f1)** as recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). Craig upgraded the project from 6000.6.9f1 in the Editor. Keep the Editor version, package manifest, lockfile, package policy and migrated render settings together. See [Unity’s 6.7 upgrade guide](https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides/upgrade-guide-unity67).

1. **Install Unity Hub.**

   Use [Unity’s official download](https://unity.com/download).

2. **Sign in and activate your Unity license.**

   Sign in to your Unity account in Hub. Under the Settings gear, open Licenses and check for an active license. Personal licenses normally activate on sign-in. If no license appears and you qualify for Personal under Unity's terms, use Licenses > Add license > Get a free personal license. Read and accept the terms yourself. Keep the license active in Hub before opening the Editor.

3. **Install the project Editor.**

   In Hub, select **6000.7.1f1** under Installs. If needed, use the [Unity download archive](https://unity.com/releases/editor/archive). The tools assume the default Linux installation under `$HOME/Unity/Hub/Editor/6000.7.1f1/Editor`.

4. **Check Linux build support.**

   The tested installation includes `Data/PlaybackEngines/LinuxStandaloneSupport` under the Editor directory. This project targets the Linux desktop.

5. **Install your normal GitHub tools.**

   Craig is handling these installations. The command-line workflow uses Git, [GitHub CLI (`gh`)](https://cli.github.com/), and [Git LFS](https://git-lfs.com/). GitHub CLI handles account authentication and GitHub operations; Git LFS handles artwork and audio stored outside ordinary Git blobs. A desktop GitHub application is optional.

   Verify your installations in a normal terminal:

   ```bash
   git --version
   gh --version
   git lfs version
   ```

   Each command should print a version. The portable GitHub CLI and Git LFS copies, their archives, and their extracted files were deleted at Craig's request. They had not replaced system installations. The game's already-retrieved LFS assets remain in the working project; use your normal tool installations for future Git operations.

6. **Authenticate GitHub for pushes.**

   Run:

   ```bash
   gh auth login --hostname github.com --git-protocol https --web
   ```

   Follow the browser login flow using the GitHub account that owns `craig-middleton/hearthClone`. If asked whether to authenticate Git with the same credentials, answer Yes. Enter any device code on GitHub's authentication page yourself.

   Then run:

   ```bash
   gh auth setup-git --hostname github.com
   gh auth status
   ```

   The status should show your account logged in. Authentication belongs in GitHub CLI and the browser; no password or access token needs to be pasted into this chat.

7. **Prepare the existing working copy and retrieve its LFS assets.**

   The project has already been copied to:

   ```text
   /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone
   ```

   Its remote is `https://github.com/craig-middleton/hearthClone.git`, and its working branch is `main`. Use that copy consistently so the Editor and this chat operate on the same files. Do not create a new template project over this folder.

   In the same terminal, run these idempotent checks:

   ```bash
   cd "/home/craig-middleton/Documents/Codex/2026-11-12/if-x20/outputs/HearthClone"
   git lfs install --local
   git lfs pull
   git lfs fsck
   git branch --show-current
   git remote -v
   ```

   LFS supplies the artwork and audio stored as pointer files in an ordinary clone. These assets have already been retrieved and `git lfs fsck` passed during setup preparation; the commands above repeat the checks safely. A Linux-specific `.gitattributes` fix also covers the uppercase `.TTF` sample font. A failed pull needs resolving before judging missing visuals in Unity. The large extracted Desktop library is separate from the repository's existing LFS assets; leave those source folders in place.

8. **Check the commit identity.**

   Inside the working project, inspect:

   ```bash
   git config user.name
   git config user.email
   ```

   Commits use the same author identity as the previous project commits. You can change this repository's identity if you prefer a different commit email, including your GitHub-provided private commit address:

   ```bash
   git config --local user.name "Craig Middleton"
   git config --local user.email "YOUR_CHOSEN_COMMIT_EMAIL"
   ```

   Replace the example email before running the second command. This affects this project only.

9. **Register the project in Unity Hub.**

   In Hub's Projects view, choose Add / Add project from disk and select the `HearthClone` folder above. Select the folder containing `Assets`, `Packages`, and `ProjectSettings`. Associate it with **6000.7.1f1**.

   For an installation-only check without opening the existing game, create a separate empty 2D project named `UnityInstallCheck` under:

   ```text
   /home/craig-middleton/Documents/Codex/2026-11-12/if-x20/work/UnityInstallCheck
   ```

   Wait for the Editor to finish importing, confirm the empty scene is visible, and close it. This verifies that the Editor launches on Ubuntu 26.10. The test project is disposable and does not belong in the HearthClone repository.

10. **Check the project.**

    Let packages resolve and scripts compile, then open `Assets/Scenes/HearthstoneTable.unity`. Use the [verification instructions](Tools/README.md) for automated checks. Keep tests that exercise deck storage in disposable projects with a separate product name and isolated preferences. Preserve both primary and recovery data.

    Keep generated libraries, logs, credentials and external source exports out of Git. Check [HANDOFF.md](HANDOFF.md) for the current verification limits.

[Unity Linux installation](https://docs.unity.com/en-us/hub/install-hub-linux), [Unity licenses](https://docs.unity.com/en-us/hub/manage-license), [Editor installation](https://docs.unity.com/en-us/hub/add-editor), [GitHub CLI authentication](https://cli.github.com/manual/gh_auth_login), [Git credential setup](https://cli.github.com/manual/gh_auth_setup-git), [Git LFS](https://git-lfs.com/).


## Running Editor workflow

For operations through the local Editor API, keep the project open in Unity. The project pins `com.unity.pipeline` 1.0.1. The installed CLI can fail discovery when the sandbox cannot see the Editor PID. `Tools/editor_api.py` uses the documented loopback API and the project descriptor instead. It reads the token from ignored `Library/` at request time. Do not copy that descriptor or its token into Git.

See `Docs/VISUAL_OVERHAUL.md` for scene paths, the rebuild command, asset provenance, verification, and remaining polish. Future scene changes should go through the running Editor API.
