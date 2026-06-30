public static class ArrayExtensions
{
    public static T[] GetRow<T>(this T[,] array, int row)
    {
        int cols = array.GetLength(1);

        T[] result = new T[cols];

        for (int i = 0; i < cols; i++)
            result[i] = array[row, i];

        return result;
    }

    public static T[] GetColumn<T>(this T[,] array, int col)
    {
        int rows = array.GetLength(0);

        T[] result = new T[rows];

        for (int i = 0; i < rows; i++)
            result[i] = array[i, col];

        return result;
    }
}