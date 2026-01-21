using System.Collections;
using System.Reflection;

namespace EmployeeDetails.Helpers
{
    /*
        Make sure the ViewModel class has the same public properties
        (name and compatible type) as the DBModel class.

        The ObjectMapper supports:
        - Mapping from DB models to ViewModels
        - Mapping from ViewModels back to DB models
        - Mapping of nested objects
        - Mapping of collections (IEnumerable)
        - Mapping into existing instances (MapInto)

        -------------------------------------------------------------
        BASIC MAPPING (creates a new instance)
        -------------------------------------------------------------

        From DB model to ViewModel:
        var viewModel = ObjectMapper.Map<DBModel, ViewModel>(dbEntity);

        From ViewModel to DB model:
        var dbModel = ObjectMapper.Map<ViewModel, DBModel>(viewModel);

        Collections are mapped automatically:
        var viewModels = dbList
            .Select(item => ObjectMapper.Map<DBModel, ViewModel>(item))
            .ToList();

        -------------------------------------------------------------
        MAP INTO EXISTING INSTANCE (does NOT create a new object)
        -------------------------------------------------------------

        Useful when:
        - You are inside a constructor
        - You want to update an existing object
        - You want to preserve bindings or references (e.g. ObservableObject)

        Example: mapping DB model into an existing ViewModel instance
        ObjectMapper.MapInto(dbEntity, existingViewModel);

        Example: mapping ViewModel changes back into an existing DB model
        ObjectMapper.MapInto(viewModel, existingDbModel);

        Example usage inside a ViewModel constructor:
        public ViewModel(DBModel model)
        {
            ObjectMapper.MapInto(model, this);
        }

        Example usage for updating an existing ViewModel:
        public void UpdateFrom(ViewModel source)
        {
            ObjectMapper.MapInto(source, this);
        }

        -------------------------------------------------------------
        IMPORTANT NOTES
        -------------------------------------------------------------

        - Map<TSource, TTarget>() always creates a NEW instance
        - MapInto<TSource, TTarget>() updates an EXISTING instance
        - Both methods require matching property names
        - Both methods work with nested objects and collections
    */

    public static class ObjectMapper
    {
        public static TTarget Map<TSource, TTarget>(TSource source)
            where TTarget : class, new()
            where TSource : class
        {
            if (source == null) return new TTarget();

            var target = new TTarget();
            MapInto(source, target);
            return target;
        }

        public static void MapInto<TSource, TTarget>(TSource source, TTarget target)
            where TSource : class
            where TTarget : class
        {
            if (source == null || target == null) return;

            var sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var targetProps = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var sProp in sourceProps)
            {
                var tProp = targetProps.FirstOrDefault(p => p.Name == sProp.Name && p.CanWrite);
                if (tProp == null) continue;

                var value = sProp.GetValue(source);
                if (value == null)
                {
                    tProp.SetValue(target, null);
                    continue;
                }

                var sourceType = sProp.PropertyType;
                var targetType = tProp.PropertyType;

                // -------------------------------------------------
                // DateOnly <-> DateTime conversions
                // -------------------------------------------------

                if (sourceType == typeof(DateOnly) && targetType == typeof(DateTime))
                {
                    var dateOnly = (DateOnly)value;
                    tProp.SetValue(target, dateOnly.ToDateTime(TimeOnly.MinValue));
                    continue;
                }

                if (sourceType == typeof(DateTime) && targetType == typeof(DateOnly))
                {
                    var dateTime = (DateTime)value;
                    tProp.SetValue(target, DateOnly.FromDateTime(dateTime));
                    continue;
                }

                // -------------------------------------------------
                // Direct assignable types
                // -------------------------------------------------

                if (targetType.IsAssignableFrom(sourceType))
                {
                    tProp.SetValue(target, value);
                    continue;
                }

                // -------------------------------------------------
                // Primitive, string, enum
                // -------------------------------------------------

                if (targetType.IsPrimitive || targetType == typeof(string) || targetType.IsEnum)
                {
                    tProp.SetValue(target, value);
                    continue;
                }

                // -------------------------------------------------
                // Collections
                // -------------------------------------------------

                if (typeof(IEnumerable).IsAssignableFrom(targetType) &&
                    targetType.IsGenericType &&
                    targetType != typeof(string))
                {
                    var itemType = targetType.GetGenericArguments()[0];
                    var listType = typeof(List<>).MakeGenericType(itemType);
                    var list = (IList)Activator.CreateInstance(listType)!;

                    foreach (var item in (IEnumerable)value)
                    {
                        var mapMethod = typeof(ObjectMapper)
                            .GetMethod(nameof(Map), BindingFlags.Public | BindingFlags.Static)!
                            .MakeGenericMethod(item.GetType(), itemType);

                        list.Add(mapMethod.Invoke(null, new[] { item }));
                    }

                    tProp.SetValue(target, list);
                    continue;
                }

                // -------------------------------------------------
                // Nested objects
                // -------------------------------------------------

                if (targetType.IsClass)
                {
                    var mapMethod = typeof(ObjectMapper)
                        .GetMethod(nameof(Map), BindingFlags.Public | BindingFlags.Static)!
                        .MakeGenericMethod(sourceType, targetType);

                    tProp.SetValue(target, mapMethod.Invoke(null, new[] { value }));
                }
            }
        }
    }
}
