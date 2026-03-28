using System;

namespace lesson_17_hometask;

public static class Cache<T>
{
    static List<T> list = [];
    public static void Add(T t)
    {
        list.Add(t);
    }
    public static List<T> Get()
    {
        return list;
    }
    public static void Remove(T t)
    {
        list.Remove(t);
    }
}
