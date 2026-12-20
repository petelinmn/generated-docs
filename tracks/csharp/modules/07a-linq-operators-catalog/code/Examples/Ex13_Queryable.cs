using System.Linq.Expressions;
using static Examples.Data;

namespace Examples;

public static class Queryables
{
    #region expression
    public static (string, string) Expressions()
    {
        IQueryable<Person> query = People.AsQueryable()
            .Where(p => p.Age > 30)
            .OrderBy(p => p.Name);
        var call = (MethodCallExpression)query.Expression;
        return (call.Method.Name, Join(query.Select(p => p.Name)));   // the tree is data until enumerated
    }
    #endregion

    #region as-enumerable
    public static string SwitchToMemory()
    {
        var names = People.AsQueryable()
            .Where(p => p.Age > 24)          // would become SQL with a database provider
            .AsEnumerable()                  // from here on LINQ to Objects
            .Where(p => p.Name.Reverse().First() == 'e')   // not translatable
            .Select(p => p.Name);
        return Join(names);                  // "Dee Eve"
    }
    #endregion
}
