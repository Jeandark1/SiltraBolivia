using System;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.Common.Utils
{
    /// <summary>
    /// Clase estática con métodos de utilidad generales
    /// </summary>
    public class GeneralFunctions
    {

    }
    public static class EnumExtensions
    {
        public static T ToEnum<T>(this string value, T defaultValue) where T : struct
        {
            if (string.IsNullOrEmpty(value))
                return defaultValue;

            return Enum.TryParse(value, true, out T result) ? result : defaultValue;
        }

        

        /// <summary>
        /// Obtiene todos los valores de un enum como lista
        /// </summary>
        /// <typeparam name="T">Tipo del enum</typeparam>
        /// <returns>Lista de valores del enum</returns>
        public static System.Collections.Generic.IEnumerable<T> GetEnumValues<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }
    }
    
    



}


