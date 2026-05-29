namespace Cslt
{
    internal class Thithucslt
    {
        static void Main(string[] args)
        {
            Console.InputEncoding=System.Text.Encoding.UTF8;
            Console.OutputEncoding=System.Text.Encoding.UTF8;
            //Bài 1: Hóa đơn tiền nước
            string hoTen;
            int cu, moi;
            Console.Write("Nhap ho ten khach hang: ");
            hoTen = Console.ReadLine();
            do
            {
                Console.WriteLine("Nhap chi so cu: ");
                cu = int.Parse(Console.ReadLine());
                Console.WriteLine("Nhap chi so moi: ");
                moi = int.Parse(Console.ReadLine());
                if (cu < 0 || moi < 0 || moi < cu)
                {
                    Console.WriteLine("Chi so khong hop le, vui long nhap lai!");
                }
            } while (cu < 0 || moi < 0 || moi < cu);
            int soNuoc = moi - cu;
            double tienNuoc;
            if (soNuoc <= 50)
            {
                tienNuoc = soNuoc * 8000;
            }
            else if (soNuoc <= 100)
            {
                tienNuoc = 50 * 8000 + (soNuoc - 50) * 10000;
            }
            else
            {
                tienNuoc = 50 * 8000 + 50 * 10000 + (soNuoc - 100) * 12000;
            }
            double phuPhi = tienNuoc * 0.05;
            double vat = (tienNuoc + phuPhi) * 0.10;
            double tong = tienNuoc + phuPhi + vat;

            Console.WriteLine("Khach hang: " + hoTen);
            Console.WriteLine("Chi so cu: " + cu);
            Console.WriteLine("Chi so moi: " + moi);
            Console.WriteLine("So nuoc: " + soNuoc);
            Console.WriteLine("Tien nuoc: " + tienNuoc.ToString("N0"));
            Console.WriteLine("Phu phi: " + phuPhi.ToString("N0"));
            Console.WriteLine("Vat: " + vat.ToString("N0"));
            Console.WriteLine("Tong tien: " + tong.ToString("N0"));

            //Bài 2: Di chuyển ký tự trong khung hình chữ nhật
            Console.Write("Nhập một ký tự bất kỳ: ");
                char kyTu = Console.ReadKey().KeyChar;
                Console.WriteLine();
                Console.Write("Nhập tốc độ di chuyển (delay - ms): ");
                int delay = int.Parse(Console.ReadLine());

                Console.Clear();
                Console.CursorVisible = false; // Ẩn con trỏ nhấp nháy cho đẹp

                int x = 0, y = 0; // Tọa độ hiện tại
                int width = 40, height = 15; // Kích thước khung hình chữ nhật
                int dx = 1, dy = 0; // Hướng di chuyển ban đầu (Sang phải)

                Console.WriteLine("Nhấn phím BẤT KỲ để dừng lại...");

                while (!Console.KeyAvailable) // Chạy lặp lại tới khi có phím bấm
                {
                    // Vẽ ký tự tại vị trí mới
                    Console.SetCursorPosition(x, y + 2); // +2 để không đè lên dòng hướng dẫn ở trên
                    Console.Write(kyTu);

                    Thread.Sleep(delay);

                    // Xóa ký tự ở vị trí cũ
                    Console.SetCursorPosition(x, y + 2);
                    Console.Write(' ');

                    // Cập nhật tọa độ
                    x += dx;
                    y += dy;

                    // Chuyển hướng khi đụng góc hình chữ nhật
                    if (x == width && y == 0) { dx = 0; dy = 1; }       // Đụng góc trên-phải -> Đi xuống
                    else if (x == width && y == height) { dx = -1; dy = 0; } // Đụng góc dưới-phải -> Đi trái
                    else if (x == 0 && y == height) { dx = 0; dy = -1; }    // Đụng góc dưới-trái -> Đi lên
                    else if (x == 0 && y == 0) { dx = 1; dy = 0; }          // Đụng góc trên-trái -> Đi phải
                }

                Console.ReadKey(true); // Đọc bỏ phím vừa bấm để không bị trôi ra ngoài Menu
                Console.CursorVisible = true;
                Console.Clear();
           
            

            //Bài 3: Ma trận vuông n x n, nhập vào một số nguyên dương k. Hãy đếm số lượng phần tử trong ma trận thỏa mãn
            Console.Write("Nhập kích thước ma trận vuông n: ");
            int n = int.Parse(Console.ReadLine());
            int[,] matrix = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Nhập phần tử [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.Write("Nhập số nguyên dương k: ");
            int k = int.Parse(Console.ReadLine());

            int count = 0;
            double sum = 0;
            int min = int.MaxValue;
            bool found = false;

            // Duyệt ma trận tìm các phần tử < k và là số lẻ
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j] < k && matrix[i, j] % 2 != 0)
                    {
                        count++;
                        sum += matrix[i, j];
                        found = true;

                        if (matrix[i, j] < min)
                        {
                            min = matrix[i, j];
                        }
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Không tồn tại");
            }
            else
            {
                Console.WriteLine($"\nSố lượng phần tử thỏa điều kiện: {count}");
                Console.WriteLine($"Trung bình cộng các phần tử thỏa: {sum / count}");
                Console.WriteLine($"Phần tử nhỏ nhất thỏa điều kiện: {min}");

                Console.Write("Vị trí của (các) phần tử nhỏ nhất: ");
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (matrix[i, j] == min)
                        {
                            Console.Write($"[{i},{j}]  ");
                        }
                    }
                }
                Console.WriteLine();
            }

            //Bài 4: Nhập vào một chuỗi S. Thực hiện các yêu cầu sau:
            Console.Write("Nhập chuỗi S: ");
            string S = Console.ReadLine();

            // 1. Độ dài chuỗi (Không dùng .Length)
            int length = 0;
            foreach (char c in S) length++;
            Console.WriteLine($"\nĐộ dài chuỗi: {length}");

            // 2. Đếm ký tự (Không dùng hàm có sẵn)
            int countLetter = 0;
            int countSpecial = 0;

            for (int i = 0; i < length; i++)
            {
                char c = S[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    countLetter++;
                }
                else if (!(c >= '0' && c <= '9') && c != ' ')
                {
                    countSpecial++;
                }
            }
            Console.WriteLine($"Số lượng chữ cái: {countLetter}");
            Console.WriteLine($"Số lượng ký tự đặc biệt: {countSpecial}");

            // 3. Chữ cái đầu viết thường, còn lại viết hoa
            string formatStr = "";
            bool newWord = true;

            for (int i = 0; i < length; i++)
            {
                char c = S[i];
                if (c == ' ')
                {
                    formatStr += c;
                    newWord = true;
                }
                else
                {
                    if (newWord)
                    {
                        // Viết thường (Chuyển Hoa thành Thường)
                        if (c >= 'A' && c <= 'Z') formatStr += (char)(c + 32);
                        else formatStr += c;
                        newWord = false;
                    }
                    else
                    {
                        // Viết hoa (Chuyển Thường thành Hoa)
                        if (c >= 'a' && c <= 'z') formatStr += (char)(c - 32);
                        else formatStr += c;
                    }
                }
            }
            Console.WriteLine($"Chuỗi theo format (hELLO wORLD): {formatStr}");

            // 4. Đảo ngược các từ trong chuỗi (Không dùng Split hay Reverse)
            string reversedStr = "";
            string currentWord = "";

            for (int i = 0; i < length; i++)
            {
                if (S[i] != ' ')
                {
                    currentWord += S[i];
                }
                else
                {
                    if (currentWord != "")
                    {
                        // Chèn từ mới gom được vào ĐẦU chuỗi kết quả
                        reversedStr = currentWord + (reversedStr == "" ? "" : " ") + reversedStr;
                        currentWord = "";
                    }
                }
            }
            if (currentWord != "")
            {
                reversedStr = currentWord + (reversedStr == "" ? "" : " ") + reversedStr;
            }

            Console.WriteLine($"Chuỗi đảo ngược thứ tự từ: {reversedStr}");
        }
    }
    
    
}
