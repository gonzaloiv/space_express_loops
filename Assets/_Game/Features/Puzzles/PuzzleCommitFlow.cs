using System;
using DigitalLove.Audio;
using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping
{
    // The landing sequence for a pinch: commit the edit and launch, or put the committed run back
    // when the pinch changed nothing. The controller keeps the field and gesture handling.
    public sealed class PuzzleCommitFlow
    {
        private readonly SpaceShapingView view;
        private readonly PuzzlePreview preview;
        private readonly SynthCuePlayer cuePlayer;
        private readonly SynthPatch launchCue;
        private readonly PuzzleCommitHooks hooks;

        public PuzzleCommitFlow(
            SpaceShapingView view, PuzzlePreview preview, SynthCuePlayer cuePlayer,
            SynthPatch launchCue, PuzzleCommitHooks hooks)
        {
            this.view = view;
            this.preview = preview;
            this.cuePlayer = cuePlayer;
            this.launchCue = launchCue;
            this.hooks = hooks;
        }

        public void Commit(PuzzleRun run)
        {
            if (!run.TryCommitPreview(out ZoneRefusal refusal))
            {
                preview.Reset();
                Restore(run);
                view.Refuse(refusal);
                return;
            }

            hooks.PushField();
            view.HideBaseline();
            view.TravelShips(run.Session, run.LastResults, true);
            cuePlayer.Play(launchCue);
        }

        private void Restore(PuzzleRun run)
        {
            view.StopShips();
            run.SimulatePreview();
            PuzzlePreview.Apply(run, view);
            view.ShowTrajectories(run.Session, run.LastResults, false);
            hooks.PublishReadout();
        }
    }

    // What the flow borrows from the controller, so it never owns the field or the readout.
    public readonly struct PuzzleCommitHooks
    {
        public readonly Action PushField;
        public readonly Action PublishReadout;

        public PuzzleCommitHooks(Action pushField, Action publishReadout)
        {
            PushField = pushField;
            PublishReadout = publishReadout;
        }
    }
}
