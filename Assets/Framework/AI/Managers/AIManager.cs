namespace Ckn.Framework.AI.Managers;

using Ckn.Framework.AI.Interfaces;
using System.Collections.Generic;

/// <summary>
/// Tüm yapay zeka ajanlarının yönetimini sağlayan servis.
/// </summary>
public class AIManager : IAIManager
{
    private List<IAgent> _agents = new();

    /// <inheritdoc/>
    public void UpdateAI()
    {
        foreach (var agent in _agents)
            agent.Act();
    }

    /// <inheritdoc/>
    public void RegisterAgent(IAgent agent) => _agents.Add(agent);

    /// <inheritdoc/>
    public void UnregisterAgent(IAgent agent) => _agents.Remove(agent);
}