using System;

class Program
{
    internal class B6
    {        /// <summary>
             /// 1. to calculate the average value of array elements.
             /// 2. to test if an array contains a specific value.
             /// 3. to find the index of an array element.
             /// 4. to remove a specific element from an array.
             /// 5. to find the maximum and minimum value of an array.
             /// 6. to reverse an array of integer values.
             /// 7. to find duplicate values in an array of values.
             /// 8. to remove duplicate elements from an array.
             /// </summary>
             /// <param name="args"></param>

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random rnd = new Random();
            int[] a = new int[10];

            Console.WriteLine("Mười số ngẫu nhiên:");

            for (int i = 0; i < 10; i++)
            {
                a[i] = rnd.Next(0, 100);
                Console.Write(a[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine($"Trung bình cộng: {CalcAvrg(a)}");

            Console.Write($"\nNhập giá trị cần tìm: ");
            int value = int.Parse(Console.ReadLine());
            Console.WriteLine(ContainsValue(a, value) ? $"\nMảng có chứa giá trị {value}" : $"\nMảng không chứa giá trị {value}");

            Console.WriteLine("Nhập giá trị số cần tìm để tìm vị trí");
            int value1 = Convert.ToInt32(Console.ReadLine());
            int index = FindIndex(a, value1);
            if (index != -1) Console.WriteLine($"\nGiá trị {value1} được tìm thấy tại chỉ số {index + 1}");
            else Console.WriteLine($"\nGiá trị {value1} không được tìm thấy trong mảng");

            Console.WriteLine("Nhập số muốn xóa");
            int removeValue = Convert.ToInt32(Console.ReadLine());
            int[] newArray = RemoveElement(a, removeValue);
            Console.WriteLine($"\n \tMảng sau khi xóa");
            foreach (int after in newArray)
            {
                Console.Write(after + " ");
            }

            int[] x = FindMaxMin(a);
            Console.WriteLine($"\nGiá trị lớn nhất là: {x[0]}\nGiá trị nhỏ nhất là: {x[1]}");

            Console.WriteLine("\nMảng đảo ngược:");
            int[] reversedArray = ReverseArray(a);
            foreach (int num in reversedArray)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            int[] duplicates = FindDuplicates(a);
            if (duplicates.Length > 0)
            {
                Console.WriteLine("\nCác giá trị trùng lặp trong mảng:");
                foreach (int dup in duplicates)
                {
                    Console.Write(dup + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("\nKhông có giá trị trùng lặp trong mảng.");
            }

            int[] uniqueArray = RemoveDuplicates(a);
            Console.WriteLine("\nMảng sau khi loại bỏ các phần tử trùng lặp:");
            foreach (int unique in uniqueArray)
            {
                Console.Write(unique + " ");
            }
            Console.WriteLine();
        }

        static float CalcAvrg(int[] a)
        {
            float sum = 0f;

            foreach (int i in a)
            {
                sum += i;  // Cộng dồn các giá trị trong mảng
            }

            return sum / a.Length;  // Tính trung bình cộng
        }
        static bool ContainsValue(int[] a, int value)
        {
            foreach (int i in a)
            {
                if (i == value)  // Kiểm tra nếu giá trị hiện tại bằng giá trị cần tìm
                {
                    return true;  // Trả về true nếu tìm thấy
                }
            }
            return false;  // Trả về false nếu không tìm thấy
        }
        static int FindIndex(int[] a, int value)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == value)  // Kiểm tra nếu giá trị hiện tại bằng giá trị cần tìm
                {
                    return i;  // Trả về chỉ số nếu tìm thấy
                }
            }
            return -1;  // Trả về -1 nếu không tìm thấy
        }
        static int[] RemoveElement(int[] a, int value)
        {
            int index = Array.IndexOf(a, value);
            if (index == -1)
                return a;

            int[] result = new int[a.Length - 1];
            int j = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (i == index) continue;   // bỏ qua phần tử cần xóa
                result[j++] = a[i];
            }
            return result;
        }
        static int[] FindMaxMin(int[] a)
        {
            int max = a[0];
            int min = a[0];
            foreach (int num in a)
            {
                if (num > max) max = num;
                if (num < min) min = num;
            }
            return new int[] { max, min };
        }
        static int[] ReverseArray(int[] a)
        {
            int left = 0;
            int right = a.Length - 1;
            while (left < right)
            {
                int temp = a[left];
                a[left] = a[right];
                a[right] = temp;
                left++;
                right--;
            }
            return a;
        }
        static int[] FindDuplicates(int[] a)
        {
            int n = a.Length;
            Array.Sort(a);
            int[] duplicates = new int[n];
            int count = 0;
            for (int i = 1; i < n; i++)
            {
                if (a[i] == a[i - 1] && (count == 0 || duplicates[count - 1] != a[i]))
                {
                    duplicates[count++] = a[i];
                }
            }
            Array.Resize(ref duplicates, count);
            return duplicates;
        }
        static int[] RemoveDuplicates(int[] a)
        {
            Array.Sort(a);
            int n = a.Length;
            if (n == 0 || n == 1) return a;
            int[] temp = new int[n];
            int j = 0;
            for (int i = 0; i < n - 1; i++)
            {
                if (a[i] != a[i + 1])
                {
                    temp[j++] = a[i];
                }
            }
            temp[j++] = a[n - 1];
            int[] result = new int[j];
            Array.Copy(temp, result, j);
            return result;
        }
    }
}