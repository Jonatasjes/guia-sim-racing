namespace GuiaSimRacing.Domain.Repositories.Compatibility;

public interface ICompatibilityReadOnlyRepository
{
    /// <summary>
    /// Compatibilidades em que algum dos componentes aparece como origem ou destino,
    /// com os componentes de origem, destino e obrigatório carregados, sem rastreamento.
    /// </summary>
    Task<List<Entities.Compatibility>> GetByComponentIds(List<Guid> componentIds);

    /// <summary>Todas as compatibilidades, com origem, destino e obrigatório carregados, sem rastreamento.</summary>
    Task<List<Entities.Compatibility>> GetAll();
}
