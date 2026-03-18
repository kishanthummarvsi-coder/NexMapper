using NexMapper.Configuration;
using System.Linq.Expressions;

namespace NexMapper.Expressions
{
    public static class ExpressionBuilder
    {
        //public static Delegate Build(TypeMap map, MapperConfiguration config)
        //{
        //    var sourceParam = Expression.Parameter(map.SourceType, "src");

        //    var bindings = new List<MemberBinding>();

        //    var sourceProps = map.SourceType.GetProperties();
        //    var destProps = map.DestinationType.GetProperties();

        //    foreach (var destProp in destProps)
        //    {
        //        Expression valueExpr = null;

        //        // 🔹 Custom mapping
        //        if (map.CustomMappings.TryGetValue(destProp.Name, out var custom))
        //        {
        //            var invokeExpr = Expression.Invoke(
        //                Expression.Constant(custom),
        //                Expression.Convert(sourceParam, typeof(object))
        //            );

        //            valueExpr = Expression.Convert(invokeExpr, destProp.PropertyType);
        //        }
        //        else
        //        {
        //            var sourceProp = sourceProps.FirstOrDefault(p => p.Name == destProp.Name);

        //            if (sourceProp == null)
        //                continue;

        //            valueExpr = Expression.Property(sourceParam, sourceProp);
        //        }

        //        var bind = Expression.Bind(destProp, valueExpr);
        //        bindings.Add(bind);
        //    }

        //    var body = Expression.MemberInit(Expression.New(map.DestinationType), bindings);

        //    var lambdaType = typeof(Func<,>).MakeGenericType(map.SourceType, map.DestinationType);

        //    return Expression.Lambda(lambdaType, body, sourceParam).Compile();
        //}

        public static Delegate Build(TypeMap map, MapperConfiguration config)
        {
            var sourceParam = Expression.Parameter(map.SourceType, "src");

            var bindings = new List<MemberBinding>();

            var sourceProps = map.SourceType.GetProperties();
            var destProps = map.DestinationType.GetProperties();

            foreach (var destProp in destProps)
            {
                Expression valueExpr = null;

                if (map.CustomMappings.TryGetValue(destProp.Name, out var custom))
                {
                    var invokeExpr = Expression.Invoke(
                        Expression.Constant(custom),
                        Expression.Convert(sourceParam, typeof(object))
                    );

                    valueExpr = Expression.Convert(invokeExpr, destProp.PropertyType);
                }
                else
                {
                    var sourceProp = sourceProps.FirstOrDefault(p => p.Name == destProp.Name);

                    if (sourceProp == null)
                        continue;

                    var sourcePropertyExpr = Expression.Property(sourceParam, sourceProp);

                    if (sourceProp.PropertyType != destProp.PropertyType &&
                        !IsSimpleType(destProp.PropertyType))
                    {
                        try
                        {
                            var nestedMap = config.GetMap(sourceProp.PropertyType, destProp.PropertyType);

                            var nestedDelegate = nestedMap.CompiledDelegate;

                            if (nestedDelegate != null)
                            {
                                var invokeNested = Expression.Invoke(
                                    Expression.Constant(nestedDelegate),
                                    sourcePropertyExpr
                                );

                                // ⚠️ Null safety (basic)
                                if (!sourceProp.PropertyType.IsValueType)
                                {
                                    valueExpr = Expression.Condition(
                                        Expression.Equal(sourcePropertyExpr, Expression.Constant(null)),
                                        Expression.Constant(null, destProp.PropertyType),
                                        Expression.Convert(invokeNested, destProp.PropertyType)
                                    );
                                }
                                else
                                {
                                    valueExpr = Expression.Convert(invokeNested, destProp.PropertyType);
                                }
                            }
                        }
                        catch
                        {
                            // no nested map found → fallback
                            continue;
                        }
                    }
                    else
                    {
                        // 🔹 3. Direct mapping
                        valueExpr = sourcePropertyExpr;
                    }
                }

                if (valueExpr == null)
                    continue;

                var bind = Expression.Bind(destProp, valueExpr);
                bindings.Add(bind);
            }

            var body = Expression.MemberInit(
                Expression.New(map.DestinationType),
                bindings
            );

            var lambdaType = typeof(Func<,>).MakeGenericType(map.SourceType, map.DestinationType);

            return Expression.Lambda(lambdaType, body, sourceParam).Compile();
        }

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive
                   || type.IsEnum
                   || type == typeof(string)
                   || type == typeof(decimal)
                   || type == typeof(DateTime)
                   || type == typeof(DateOnly)
                   || type == typeof(Guid);
        }
    }
}
