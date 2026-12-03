// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Testing;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Rulesets.Osu;
using osu.Game.Screens.Edit;
using osu.Game.Screens.Edit.Components.Timelines.Summary;
using osu.Game.Screens.Edit.Components.Timelines.Summary.Parts;
using osuTK;

namespace osu.Game.Tests.Visual.Editing
{
    [TestFixture]
    public partial class TestSceneEditorSummaryTimeline : EditorClockTestScene
    {
        [Cached(typeof(EditorBeatmap))]
        private readonly EditorBeatmap editorBeatmap;

        public TestSceneEditorSummaryTimeline()
        {
            var beatmap = CreateBeatmap(new OsuRuleset().RulesetInfo);

            beatmap.ControlPointInfo.Add(100000, new TimingControlPoint { BeatLength = 100 });
            beatmap.ControlPointInfo.Add(50000, new DifficultyControlPoint { SliderVelocity = 2 });
            beatmap.ControlPointInfo.Add(80000, new EffectControlPoint { KiaiMode = true });
            beatmap.ControlPointInfo.Add(110000, new EffectControlPoint { KiaiMode = false });
            beatmap.Bookmarks = new[] { 75000, 125000 };
            beatmap.Breaks.Add(new ManualBreakPeriod(90000, 120000));

            editorBeatmap = new EditorBeatmap(beatmap);
        }

        [SetUpSteps]
        public void SetUpSteps()
        {
            AddStep("create timeline", () =>
            {
                // required for track
                Beatmap.Value = CreateWorkingBeatmap(editorBeatmap.PlayableBeatmap);

                Child = new SummaryTimeline
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Size = new Vector2(500, 50)
                };
            });
        }

        [Test]
        public void TestRemovingHiddenGroupDoesNotDisplayRedundantGroups()
        {
            int displayedGroups = 0;

            AddStep("add timing points in close proximity", () =>
            {
                for (int i = 0; i < 5; i++)
                    editorBeatmap.ControlPointInfo.Add(1000 + i * 100, new TimingControlPoint { BeatLength = 100 });
            });

            AddStep("store displayed group count", () => displayedGroups = this.ChildrenOfType<GroupVisualisation>().Count());
            AddAssert("group at 1200 not displayed", () => this.ChildrenOfType<GroupVisualisation>().All(g => g.Group.Time != 1200));

            AddStep("remove group at 1200", () => editorBeatmap.ControlPointInfo.RemoveGroup(editorBeatmap.ControlPointInfo.GroupAt(1200)));
            AddAssert("displayed group count unchanged", () => this.ChildrenOfType<GroupVisualisation>().Count(), () => Is.EqualTo(displayedGroups));
        }
    }
}
