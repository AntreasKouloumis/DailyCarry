namespace OpusGrade.DailyCarry.Collections {

    /// <summary>
    /// Implement on ScriptableObject data types to make them identifiable within a Catalog.
    /// </summary>
    public interface ICatalogable {

        int CatalogId { get; }

    }

}