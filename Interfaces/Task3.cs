interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}

partial class MyArray : ISort
{
    public void SortAsc()
    {
        Array.Sort(arr);
    }

    public void SortDesc()
    {
        Array.Sort(arr);
        Array.Reverse(arr);
    }

    public void SortByParam(bool isAsc)
    {
        if (isAsc)
            SortAsc();
        else
            SortDesc();
    }
}
