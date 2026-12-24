interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

partial class MyArray : IMath
{
    public int Max()
    {
        return arr.Max();
    }

    public int Min()
    {
        return arr.Min();
    }

    public float Avg()
    {
        return (float)arr.Average();
    }

    public bool Search(int valueToSearch)
    {
        return arr.Contains(valueToSearch);
    }
}
