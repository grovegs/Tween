using GroveGames.DependencyInjection;

namespace GroveGames.Tween.Unity
{
    internal sealed class TweenerUpdater : IPreFrameUpdatable
    {
        private readonly Tweener _tweener;

        public TweenerUpdater(Tweener tweener)
        {
            _tweener = tweener;
        }

        public void PreFrameUpdate(DeltaTime deltaTime)
        {
            _tweener.Update(deltaTime.Scaled, deltaTime.Unscaled);
        }
    }
}
