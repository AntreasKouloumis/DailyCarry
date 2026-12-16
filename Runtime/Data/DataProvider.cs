using System.Threading.Tasks;
using UnityEngine;

namespace OpusGrade.DailyCarry.Data {

    /// <summary>
    /// Static access point for the project's <see cref="IDataProvider"/>.
    /// Register once at startup: <c>DataProvider.Register(myProvider);</c>
    /// </summary>
    public static class DataProvider {

        private static IDataProvider _current;

        public static bool IsRegistered => _current != null;

        /// <summary>Completes when the registered provider has loaded. Completed immediately if none is registered.</summary>
        public static Task InitialiseTask => _current?.InitialiseTask ?? Task.CompletedTask;

        public static void Register(IDataProvider provider) => _current = provider;

        public static T Get<T>() where T : ScriptableObject {
            if (_current != null) return _current.Get<T>();

            Debug.LogError($"DataProvider.Get: No IDataProvider registered (requested {typeof(T).Name}).");

            return null;
        }

        public static T Get<T>(string id) where T : ScriptableObject {
            if (_current != null) return _current.Get<T>(id);

            Debug.LogError($"DataProvider.Get: No IDataProvider registered (requested '{id}').");

            return null;
        }

    }

}
