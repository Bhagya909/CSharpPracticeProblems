internal class Program
{
    private static void Main(string[] args)
    {

        Console.WriteLine("enter employee type: ");
        var emptype = Console.ReadLine();
        Console.WriteLine("enter base salary: ");
        long sal;
        if (!long.TryParse(Console.ReadLine(), out sal))
        {
            Console.WriteLine("Invalid salary input.");
            return;
        }
        float bonus = 0f;

        if(emptype.ToLower() == "full-time")
        {
            bonus = 0.2f;
        }
        else  if(emptype.ToLower() == "part-time")
        {
            bonus = 0.1f;
        }
        else
        {
            bonus = 0f;
        }
        float tax = 0f;
        if(sal > 50000)
        {
            tax = 0.2f;
        }
        else
        {
            tax = 0.1f;
        }
        Console.WriteLine("final salary after bonus and tax is");
        double finalSalary = 0;
        if (bonus > 0)
        {

            finalSalary = sal + (sal * bonus) - (sal * tax);
        }
        else
        {
            finalSalary = sal - (sal * tax);
        }
        Console.WriteLine(finalSalary);


        //Console.WriteLine("enter number of items: ");
        //int items = int.Parse(Console.ReadLine());
        //float totalprice = 0;
        //int price = 0;
        //int quantity = 0;
        //for(int i=1;i<=items;i++)
        //{
        //    Console.WriteLine($"enter price of item {i}:");
        //    price = int.Parse(Console.ReadLine());
        //    Console.WriteLine($"enter quantity of item {i}: ");
        //    quantity = int.Parse(Console.ReadLine());
        //    totalprice = totalprice + (price*quantity);
        //}

        //if (totalprice > 5000)
        //{
        //    Console.WriteLine($"20% dicount is applied on total price {totalprice}");
        //    Console.WriteLine($"Now the total amount is: {totalprice - (totalprice * 0.2)}");
        //}
        //else if(totalprice > 2000)
        //{
        //    Console.WriteLine($"15% dicount is applied on total price {totalprice}");
        //    Console.WriteLine($"Now the total amount is: {totalprice - (totalprice * 0.15)}");
        //}
        //else
        //{
        //    Console.WriteLine($"no dicount is applied on total price {totalprice}");
        //    Console.WriteLine($"Now the total amount is: {totalprice}");
        //}

        //Console.WriteLine("after adding 18% GST");
        //Console.WriteLine("the final amount is: " + (totalprice + (totalprice * 0.18)));






        //decimal balance = 1000;  
        //int transactions = 0;
        //int maxTransactions = 5;

        //while (true)
        //{
        //    if (transactions >= maxTransactions)
        //    {
        //        Console.WriteLine("Transaction limit reached (5).");
        //        break;
        //    }

        //    Console.WriteLine("--- Banking Menu ---");
        //    Console.WriteLine("1. Deposit");
        //    Console.WriteLine("2. Withdraw");
        //    Console.WriteLine("3. Check Balance");
        //    Console.WriteLine("4. Exit");
        //    Console.Write("Enter your choice: ");

        //    int choice;
        //    if (!int.TryParse(Console.ReadLine(), out choice))
        //    {
        //        Console.WriteLine("Invalid input. Try again.");
        //        continue;
        //    }

        //    switch (choice)
        //    {
        //        case 1: // Deposit
        //            Console.Write("Enter amount to deposit: ");
        //            decimal deposit;
        //            if (decimal.TryParse(Console.ReadLine(), out deposit) && deposit > 0)
        //            {
        //                balance += deposit;
        //                transactions++;
        //                Console.WriteLine("Deposit successful.");
        //            }
        //            else
        //            {
        //                Console.WriteLine("Invalid amount.");
        //            }
        //            break;

        //        case 2: // Withdraw
        //            Console.Write("Enter amount to withdraw: ");
        //            decimal withdraw;
        //            if (decimal.TryParse(Console.ReadLine(), out withdraw) && withdraw > 0)
        //            {
        //                if (withdraw <= balance)
        //                {
        //                    balance -= withdraw;
        //                    transactions++;
        //                    Console.WriteLine("Withdrawal successful.");
        //                }
        //                else
        //                {
        //                    Console.WriteLine("Insufficient balance.");
        //                }
        //            }
        //            else
        //            {
        //                Console.WriteLine("Invalid amount.");
        //            }
        //            break;

        //        case 3: // Check balance
        //            Console.WriteLine($"Current Balance: {balance}");
        //            break;

        //        case 4: // Exit
        //            Console.WriteLine("Thank you for using the banking system.");
        //            return;

        //        default:
        //            Console.WriteLine("Invalid choice. Try again.");
        //            break;
        //    }
        //}

        //Console.WriteLine("Program ended.");






        //Console.WriteLine("enter a number: ");
        //int number = int.Parse(Console.ReadLine());

        //for (int i = 1; i <= number; i++)
        //{
        //    if (i % 2 == 0)
        //    {
        //        Console.WriteLine(i + " is Even");
        //    }
        //    else
        //    {
        //        Console.WriteLine(i + " is Odd");
        //    }
        //    bool flag = false;
        //    int n = 2;
        //    while (n < i)
        //    {
        //        if ((i % n) == 0)
        //        {
        //            flag = true;
        //            break;
        //        }
        //        n++;
        //    }
        //    if (flag)
        //    {
        //        Console.WriteLine(i + " is not Prime");
        //    }
        //    else
        //    {
        //        Console.WriteLine(i + " is Prime");
        //    }
        //}




        //int[] marks = new int[5];
        //int total = 0;
        //int m = 0;
        //int failedSubjects = 0;

        //for (int i = 0; i < marks.Length; i++)
        //{
        //    Console.WriteLine($"Enter mark {i + 1}: ");
        //    m = int.Parse(Console.ReadLine());
        //    if(0<=m & m<=100)
        //    {
        //        marks[i] = m;
        //    }
        //    if (m < 50)
        //    {
        //        failedSubjects++;
        //    }
        //    total = total + marks[i];
        //}

        //float avg = total / marks.Length;
        //char grade;

        //if (avg >= 90)
        //{
        //    grade = 'A';
        //}
        //else if (avg >= 75)
        //{
        //    grade = 'B';
        //}
        //else if (avg >= 60)
        //{
        //    grade = 'C';
        //}
        //else if (avg >= 50)
        //{
        //    grade = 'D';
        //}
        //else
        //{
        //    grade = 'F';
        //}

        //Console.WriteLine("Student Score Card");
        //Console.WriteLine("Total Marks: " + total);
        //Console.WriteLine("Average Marks: " + avg);
        //Console.WriteLine("grade: " + grade);
        //Console.WriteLine("number of subjects student failed is: " + failedSubjects);








        //Console.WriteLine("enter a number: ");
        //int num = int.Parse(Console.ReadLine());
        //if (num > 0)
        //{
        //    Console.WriteLine("the number is positive");
        //}
        //else if (num < 0)
        //{
        //    Console.WriteLine("the number is negative");
        //}
        //else
        //{
        //    Console.WriteLine("the number is zero");
        //}


        //Console.WriteLine("enter a number: ");
        //int n = int.Parse(Console.ReadLine());

        //for (int i = 0; i < n; i++)
        //{
        //    Console.WriteLine(i);
        //}
    }
}