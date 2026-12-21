namespace ConvoyPrototype.Game.Session
{
    // A part of the run that a restart puts back to its start, without reloading the scene.
    public interface IRestartable
    {
        void Restart();
    }
}
