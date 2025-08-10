namespace Ckn.Framework.Level.Events;
public class LevelChangedEvent
{
    public string LevelName { get; }
    public LevelChangedEvent(string levelName) => LevelName = levelName;
}

//EventBus.Publish(new LevelChangedEvent("Level2"));