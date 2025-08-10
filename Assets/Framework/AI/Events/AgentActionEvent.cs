namespace Ckn.Framework.AI.Events;
/// <summary>
/// Bir yapay zeka ajanının gerçekleştirdiği eylemi temsil eden event veri sınıfı.
/// Modüller arası iletişimde, ajan eylemlerini bildirmek için kullanılır.
/// </summary>
public class AgentActionEvent
{
    /// <summary>
    /// Eylemi gerçekleştiren ajan kimliği.
    /// </summary>
    public int AgentId { get; }

    /// <summary>
    /// Ajanın gerçekleştirdiği eylemin adı.
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// AgentActionEvent örneği oluşturur.
    /// </summary>
    /// <param name="agentId">Ajan kimliği</param>
    /// <param name="action">Gerçekleştirilen eylem</param>
    public AgentActionEvent(int agentId, string action)
    {
        AgentId = agentId;
        Action = action;
    }
}