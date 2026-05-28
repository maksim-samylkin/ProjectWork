namespace ConsoleApp1
{
    public class Matrix
    {

        private int[,] _data;


        public Matrix(int rows, int cols)
        {
            _data = new int[rows, cols];
        }


        public Matrix(Matrix other)
        {
            int rows = other.Rows;
            int cols = other.Cols;
            _data = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    _data[i, j] = other[i, j];
                }
            }
        }


        public int Rows
        {
            get { return _data.GetLength(0); }
        }

        public int Cols
        {
            get { return _data.GetLength(1); }
        }


        public int this[int i, int j]
        {
            get { return _data[i, j]; }
            set { _data[i, j] = value; }
        }





        public void Print()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    Console.Write($"{_data[i, j],5}");
                }
                Console.WriteLine();
            }
        }


        private int Sum()
        {
            int sum = 0;
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    sum += _data[i, j];
                }
            }
            return sum;
        }


        public static Matrix operator +(Matrix a, Matrix b)
        {
            Matrix result = new Matrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Cols; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }
            return result;
        }


        public static Matrix operator -(Matrix a, Matrix b)
        {
            Matrix result = new Matrix(a.Rows, a.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < a.Cols; j++)
                {
                    result[i, j] = a[i, j] - b[i, j];
                }
            }
            return result;
        }

        public static Matrix operator *(Matrix m, int scalar)
        {
            Matrix result = new Matrix(m.Rows, m.Cols);
            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    result[i, j] = m[i, j] * scalar;
                }
            }
            return result;
        }


        public static Matrix operator *(int scalar, Matrix m)
        {
            return m * scalar;
        }


        public static Matrix operator *(Matrix a, Matrix b)
        {
            Matrix result = new Matrix(a.Rows, b.Cols);
            for (int i = 0; i < a.Rows; i++)
            {
                for (int j = 0; j < b.Cols; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < a.Cols; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }


        public static Matrix operator +(Matrix m, int num)
        {
            Matrix result = new Matrix(m.Rows, m.Cols);
            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    result[i, j] = m[i, j] + num;
                }
            }
            return result;
        }


        public static Matrix operator +(int num, Matrix m)
        {
            return m + num;
        }


        public static Matrix operator -(Matrix m, int num)
        {
            Matrix result = new Matrix(m.Rows, m.Cols);
            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    result[i, j] = m[i, j] - num;
                }
            }
            return result;
        }


        public static Matrix operator -(int num, Matrix m)
        {
            Matrix result = new Matrix(m.Rows, m.Cols);
            for (int i = 0; i < m.Rows; i++)
            {
                for (int j = 0; j < m.Cols; j++)
                {
                    result[i, j] = num - m[i, j];
                }
            }
            return result;
        }


        public static bool operator >(Matrix a, Matrix b)
        {
            return a.Sum() > b.Sum();
        }


        public static bool operator <(Matrix a, Matrix b)
        {
            return a.Sum() < b.Sum();
        }
    }
}