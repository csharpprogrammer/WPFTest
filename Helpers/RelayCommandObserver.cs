using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.Helpers
{
    public static class RelayCommandObserver
    {
        #region ENTRY POINT

        public static ObserverBuilder<TSource> Observe<TSource>(TSource source) where TSource : INotifyPropertyChanged
        {
            return new ObserverBuilder<TSource>(source);
        }

        #endregion

        #region OBSERVER BUILDER

        public class ObserverBuilder<TSource> where TSource : INotifyPropertyChanged
        {
            private readonly TSource _source;
            public ObserverBuilder(TSource source) => _source = source ?? throw new ArgumentNullException(nameof(source));

            public PropertyObserverBuilder<TProp> Property<TProp>(Expression<Func<TSource, TProp>> property)
            {
                var propName = GetPropertyName(property);
                return new PropertyObserverBuilder<TProp>(_source, propName);
            }

            public SubViewModelObserverBuilder<TSource, TSub> SubViewModel<TSub>(Func<TSource, TSub> subVMGetter)
                where TSub : class, INotifyPropertyChanged
            {
                var subVM = subVMGetter(_source);
                return new SubViewModelObserverBuilder<TSource, TSub>(_source, subVM, subVMGetter);
            }

            public ObjectObserverBuilder<TSource, TObject> Object<TObject>(Expression<Func<TSource, TObject>> property)
                where TObject : class, INotifyPropertyChanged
            {
                var propName = GetPropertyName(property);
                var obj = property.Compile().Invoke(_source);
                return new ObjectObserverBuilder<TSource, TObject>(_source, propName, obj, property);
            }

            public CollectionObserverBuilder<T> Collection<T>(Func<TSource, ObservableCollection<T>> collectionGetter)
            {
                var collection = collectionGetter(_source) ?? throw new ArgumentNullException(nameof(collectionGetter));
                return new CollectionObserverBuilder<T>(collection);
            }

            private static string GetPropertyName<TProp>(Expression<Func<TSource, TProp>> expr)
            {
                if (expr.Body is MemberExpression member) return member.Member.Name;
                if (expr.Body is UnaryExpression unary && unary.Operand is MemberExpression unaryMember)
                    return unaryMember.Member.Name;
                throw new ArgumentException("Expression is not a property");
            }
        }

        #endregion

        #region PROPERTY OBSERVER

        public class PropertyObserverBuilder<T>
        {
            private readonly INotifyPropertyChanged _source;
            private readonly string _propertyName;
            public PropertyObserverBuilder(INotifyPropertyChanged source, string propertyName)
            {
                _source = source;
                _propertyName = propertyName;
            }

            public void Commands(params IRelayCommand[] commands)
            {
                RelayCommandHelper.ObserveProperty(_source, _propertyName, commands);
            }
        }

        #endregion

        #region OBJECT OBSERVER

        public class ObjectObserverBuilder<TSource, TObject>
            where TSource : INotifyPropertyChanged
            where TObject : class, INotifyPropertyChanged
        {
            private readonly TSource _parent;
            private readonly string _propertyName;
            private readonly Func<TSource, TObject> _getter;
            private TObject? _object;

            public ObjectObserverBuilder(TSource parent, string propertyName, TObject? obj, Expression<Func<TSource, TObject>> getterExpr)
            {
                _parent = parent;
                _propertyName = propertyName;
                _object = obj;
                _getter = getterExpr.Compile();
            }

            public void ObserveAllProperties(params IRelayCommand[] commands)
            {
                void Attach(TObject? obj)
                {
                    if (obj == null) return;
                    RelayCommandHelper.ObserveAllProperties(obj, commands);
                }

                Attach(_object);

                _parent.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == _propertyName)
                    {
                        _object = _getter(_parent);
                        Attach(_object);

                        foreach (var cmd in commands)
                            cmd.NotifyCanExecuteChanged();
                    }
                };
            }
        }

        #endregion

        #region SUBVIEWMODEL OBSERVER

        public class SubViewModelObserverBuilder<TSource, TSub>
            where TSource : INotifyPropertyChanged
            where TSub : class, INotifyPropertyChanged
        {
            private readonly TSource _parentVM;
            private readonly Func<TSource, TSub> _getter;
            private TSub? _subVM;

            public SubViewModelObserverBuilder(TSource parentVM, TSub? subVM, Func<TSource, TSub> getter)
            {
                _parentVM = parentVM;
                _subVM = subVM;
                _getter = getter;
            }

            public PropertyObserverBuilder<TProp> Property<TProp>(Expression<Func<TSub, TProp>> property)
            {
                if (_subVM == null) throw new InvalidOperationException("Sub-VM is null");
                var propName = GetPropertyName(property);
                return new PropertyObserverBuilder<TProp>(_subVM, propName);
            }

            public void ObserveAllProperties(params IRelayCommand[] commands)
            {
                if (_subVM == null) return;
                RelayCommandHelper.ObserveAllProperties(_subVM, commands);

                _parentVM.PropertyChanged += (_, e) =>
                {
                    var propName = GetSubVMPropertyName(_getter);
                    if (e.PropertyName == propName)
                    {
                        _subVM = _getter(_parentVM);
                        if (_subVM != null)
                            RelayCommandHelper.ObserveAllProperties(_subVM, commands);

                        foreach (var cmd in commands)
                            cmd.NotifyCanExecuteChanged();
                    }
                };
            }

            private static string GetPropertyName<TProp>(Expression<Func<TSub, TProp>> expr)
            {
                if (expr.Body is MemberExpression member) return member.Member.Name;
                if (expr.Body is UnaryExpression unary && unary.Operand is MemberExpression unaryMember)
                    return unaryMember.Member.Name;
                throw new ArgumentException("Expression is not a property");
            }

            private static string GetSubVMPropertyName(Func<TSource, TSub> getter) => null!; // fallback
        }

        #endregion

        #region COLLECTION OBSERVER

        public class CollectionObserverBuilder<T>
        {
            private readonly ObservableCollection<T> _collection;
            public CollectionObserverBuilder(ObservableCollection<T> collection) => _collection = collection;

            public void Commands(params IRelayCommand[] commands)
            {
                RelayCommandHelper.ObserveCollection(_collection, commands);
            }
        }

        #endregion

        #region RELAY HELPER

        private static class RelayCommandHelper
        {
            public static void ObserveProperty(INotifyPropertyChanged source, string propertyName, params IRelayCommand[] commands)
            {
                if (source == null || commands == null || commands.Length == 0) return;
                source.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == propertyName)
                        Notify(commands);
                };
            }

            public static void ObserveAllProperties(INotifyPropertyChanged obj, params IRelayCommand[] commands)
            {
                if (obj == null || commands == null || commands.Length == 0) return;
                obj.PropertyChanged += (_, __) => Notify(commands);
            }

            public static void ObserveCollection<T>(ObservableCollection<T> collection, params IRelayCommand[] commands)
            {
                if (collection == null || commands == null || commands.Length == 0) return;
                collection.CollectionChanged += (_, __) => Notify(commands);
            }

            private static void Notify(params IRelayCommand[] commands)
            {
                foreach (var cmd in commands)
                    cmd.NotifyCanExecuteChanged();
            }
        }

        #endregion
    }
}
