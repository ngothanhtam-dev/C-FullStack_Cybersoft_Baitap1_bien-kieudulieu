
internal class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== DANH SÁCH BÀI TẬP ===");
            Console.WriteLine("1. Tính số ngày trong tuần và ngày lẻ");
            Console.WriteLine("2. Tính tổng giá trị đơn hàng sau giảm giá");
            Console.WriteLine("3. Chuyển đổi thời gian từ phút sang giờ và phút");
            Console.WriteLine("4. Tính tổng tiền sau khi cộng thuế VAT");
            Console.WriteLine("5. Chuyển đổi USD sang VND");
            Console.WriteLine("6. Tính số dư sau khi rút tiền");
            Console.WriteLine("7. Tính tốc độ trung bình");
            Console.WriteLine("8. Tính tỷ lệ phần trăm");
            Console.WriteLine("9. Chuyển đổi km/h sang m/s");
            Console.WriteLine("10. Tính lượng calo tiêu thụ");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn bài tập (0-10): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": BaiTap1(); break;
                case "2": BaiTap2(); break;
                case "3": BaiTap3(); break;
                case "4": BaiTap4(); break;
                case "5": BaiTap5(); break;
                case "6": BaiTap6(); break;
                case "7": BaiTap7(); break;
                case "8": BaiTap8(); break;
                case "9": BaiTap9(); break;
                case "10": BaiTap10(); break;
                case "0": return;
                default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }

    }
    // Bài tập 1: Tính số ngày trong tuần và số ngày lẻ
    // Yêu cầu: Nhập số ngày, tính số tuần và số ngày lẻ còn lại.
    // Ví dụ: 10 ngày → 1 tuần và 3 ngày.
    static void BaiTap1()
    {
        Console.WriteLine("\n=== Bài 1: Tính số ngày trong tuần và ngày lẻ ===");
        Console.Write("Nhập số ngày: ");
        int totalDays = int.Parse(Console.ReadLine());

        int weeks = totalDays / 7;
        int remainingDays = totalDays % 7;

        Console.WriteLine($"Kết quả: {weeks} tuần và {remainingDays} ngày");
    }

    // Bài tập 2: Tính tổng giá trị đơn hàng sau giảm giá
    // Yêu cầu: Nhập giá trị đơn hàng và phần trăm giảm giá, tính số tiền giảm giá và tổng tiền sau giảm.
    static void BaiTap2()
    {
        Console.WriteLine("\n=== Bài 2: Tính tổng giá trị đơn hàng sau giảm giá ===");
        Console.Write("Nhập giá trị đơn hàng: ");
        double orderValue = double.Parse(Console.ReadLine());

        Console.Write("Nhập phần trăm giảm giá (%): ");
        double discountPercent = double.Parse(Console.ReadLine());

        double discountAmount = orderValue * discountPercent / 100;
        double finalAmount = orderValue - discountAmount;

        Console.WriteLine($"Số tiền giảm: {discountAmount:C}"); // -> định dạng kiểu tiền tệ <biến>:C -> in ra có kiểu tiền tệ
        Console.WriteLine($"Tổng tiền thanh toán: {finalAmount:C}"); // -> định dạng kiểu tiền tệ <biến>:C -> in ra có kiểu tiền tệ
    }

    // Bài tập 3: Chuyển đổi thời gian từ phút sang giờ và phút
    // Yêu cầu: Nhập số phút, chuyển đổi thành giờ và phút.
    // Ví dụ: 130 phút -> 2 giờ 10 phút.
    static void BaiTap3()
    {
        Console.WriteLine("\n=== Bài 3: Chuyển đổi thời gian từ phút sang giờ và phút ===");
        Console.Write("Nhập số phút: ");
        int totalMinutes = int.Parse(Console.ReadLine());

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        Console.WriteLine($"Kết quả: {hours} giờ và {minutes} phút");
    }


    // Bài tập 4: Tính tổng tiền sau khi cộng thuế VAT
    // Yêu cầu: Nhập số tiền gốc và tỷ lệ VAT, tính tổng tiền sau thuế.
    static void BaiTap4()
    {
        Console.WriteLine("\n=== Bài 4: Tính tổng tiền sau khi cộng thuế VAT ===");
        Console.Write("Nhập số tiền gốc: ");
        double amount = double.Parse(Console.ReadLine());

        Console.Write("Nhập tỷ lệ VAT (%): ");
        double vatRate = double.Parse(Console.ReadLine());

        double vatAmount = amount * vatRate / 100;
        double totalAmount = amount + vatAmount;

        Console.WriteLine($"Tiền VAT: {vatAmount:C}"); // -> định dạng kiểu tiền tệ <biến>:C -> in ra có kiểu tiền tệ
        Console.WriteLine($"Tổng tiền sau VAT: {totalAmount:C}"); // -> định dạng kiểu tiền tệ <biến>:C -> in ra có kiểu tiền tệ
    }

    // Bài tập 5: Chuyển đổi USD sang VND
    // Yêu cầu: Nhập số tiền USD và tỷ giá USD/VND, tính số tiền VND tương ứng.
    static void BaiTap5()
    {
        Console.WriteLine("\n=== Bài 5: Chuyển đổi USD sang VND ===");
        Console.Write("Nhập số tiền (USD): ");
        double usdAmount = double.Parse(Console.ReadLine());

        Console.Write("Nhập tỷ giá USD/VND: ");
        double exchangeRate = double.Parse(Console.ReadLine());

        double vndAmount = usdAmount * exchangeRate;

        Console.WriteLine($"Số tiền VND: {vndAmount:N0} VND"); // -> định dạng kiểu số. Ví dụ: <biến>:N0 (định dạng dấu cách hàng nghìn, không có thập phân) <biến>:N2 (định dạng dấu cách hàng nghìn, không có hai số thập phân)
    }

    // Bài tập 6: Tính số dư sau khi rút tiền
    // Yêu cầu: Nhập số dư hiện tại và số tiền muốn rút, tính số dư còn lại (không kiểm tra âm).
    static void BaiTap6()
    {
        Console.WriteLine("\n=== Bài 6: Tính số dư sau khi rút tiền ===");
        Console.Write("Nhập số dư hiện tại: ");
        double currentBalance = double.Parse(Console.ReadLine());

        Console.Write("Nhập số tiền muốn rút: ");
        double withdrawAmount = double.Parse(Console.ReadLine());

        double remainingBalance = currentBalance - withdrawAmount;

        Console.WriteLine($"Số dư còn lại: {remainingBalance:C}");
    }

    // Bài tập 7: Tính tốc độ trung bình
    // Yêu cầu: Nhập quãng đường (km) và thời gian (giờ), tính tốc độ trung bình (km/h).
    static void BaiTap7()
    {
        Console.WriteLine("\n=== Bài 7: Tính tốc độ trung bình ===");
        Console.Write("Nhập quãng đường (km): ");
        double distance = double.Parse(Console.ReadLine());

        Console.Write("Nhập thời gian (giờ): ");
        double time = double.Parse(Console.ReadLine());

        double speed = distance / time;

        Console.WriteLine($"Tốc độ trung bình: {speed:F2} km/h"); // kiểm định dạng số cố định <kiểu>:F0 (làm tròn, không có thập phân) hoặc <kiểu>:F2 (làm tròn, hai số thập phân)
    }


    // Bài tập 8: Tính tỷ lệ phần trăm
    // Yêu cầu: Nhập một số và tổng số, tính tỷ lệ phần trăm của số đó trong tổng.
    static void BaiTap8()
    {
        Console.WriteLine("\n=== Bài 8: Tính tỷ lệ phần trăm ===");
        Console.Write("Nhập số cần tính: ");
        double number = double.Parse(Console.ReadLine());

        Console.Write("Nhập tổng số: ");
        double total = double.Parse(Console.ReadLine());

        double percentage = number / total;

        Console.WriteLine($"Tỷ lệ phần trăm: {percentage:P2}"); // định dạng % <kiểu>:P2 (hiển thị có hai số thập phân, kèm dấu %)
    }


    // Bài tập 9: Chuyển đổi km/h sang m/s
    // Yêu cầu: Nhập vận tốc (km/h), chuyển đổi sang m/s theo công thức: m/s = km/h ÷ 3.6
    static void BaiTap9()
    {
        Console.WriteLine("\n=== Bài 9: Chuyển đổi km/h sang m/s ===");
        Console.Write("Nhập vận tốc (km/h): ");
        double kmh = double.Parse(Console.ReadLine());

        double ms = kmh / 3.6;

        Console.WriteLine($"Vận tốc: {ms:F2} m/s");
    }


    // Bài tập 10: Tính lượng calo tiêu thụ
    // Yêu cầu: Nhập số phút tập và loại hình tập (chạy, đạp xe, bơi), tính lượng calo tiêu thụ dựa trên hệ số calo cho mỗi loại.
    static void BaiTap10()
    {
        Console.WriteLine("\n=== Bài 10: Tính lượng calo tiêu thụ ===");
        
        // Hệ số calo tiêu thụ mỗi phút cho từng loại hình
        double runningCalorie = 10;    // cal/phút
        double cyclingCalorie = 8;     // cal/phút  
        double swimmingCalorie = 7;    // cal/phút
        
        Console.WriteLine("Chọn loại hình tập:");
        Console.WriteLine("1. Chạy - 10 cal/phút");
        Console.WriteLine("2. Đạp xe - 8 cal/phút");
        Console.WriteLine("3. Bơi lội - 7 cal/phút");
        Console.Write("Lựa chọn (1-3): ");        
        int exerciseType = int.Parse(Console.ReadLine());

        Console.Write("Nhập số phút tập: ");
        int minutes = int.Parse(Console.ReadLine());
        
        double calorieRate = 0;
        string exerciseName = "";
        
        switch (exerciseType)
        {
            case 1: 
                calorieRate = runningCalorie;
                exerciseName = "chạy";
                break;
            case 2: 
                calorieRate = cyclingCalorie;
                exerciseName = "đạp xe";
                break;
            case 3: 
                calorieRate = swimmingCalorie;
                exerciseName = "bơi lội";
                break;
            default:
                Console.WriteLine("Loại hình tập không hợp lệ!");
                return;
        }
        
        double totalCalories = calorieRate * minutes;
        Console.WriteLine($"Lượng calo tiêu thụ khi {exerciseName} trong {minutes} phút: {totalCalories} cal");
    }

}