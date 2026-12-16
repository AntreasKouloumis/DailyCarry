using System.Threading.Tasks;
using UnityEngine;

namespace OpusGrade.DailyCarry.Data {

    /// <summary>
    /// Supplies ScriptableObject data to toolkit components. Each project implements this
    /// on top of its own loading (Addressables, Resources, ...) and registers it via <see cref="DataProvider"/>.
    /// </summary>
    public interface IDataProvider {

        /// <summary>Completes once the provider has finished loading its data.</summary>
        Task InitialiseTask { get; }

        T Get<T>() where T : ScriptableObject;

        T Get<T>(string id) where T : ScriptableObject;

    }

}
