
    ﻿using System;
    using System.Linq;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;
class Program
{

    static void Main(string[] args)
    {
        //ex1_1();
        //ex1_2();
        ex2();
    }
    static void ex1_1()
    //Create a jagged array and initialize it using the following values for its rows and columns; Then, display it.
    {
        Console.WriteLine("Mang rang cua");
        int[][] jagged = new int[4][];
        jagged[0] = new[] {1, 1, 1, 1 };
        jagged[1] = new[] {2, 2 };
        jagged[2] = new[] {3, 3, 3, 3 };
        jagged[3] = new[] {4, 4 };
        for (int i = 0; i < jagged.Length; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write(jagged[i][j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    static void ex1_2()
        //Create a Jagged Array with random integer numbers(or by user input) by getting the number of rows and columns from the user and printing the data
    {
        Console.WriteLine("Tao mang rang cua");
        Console.Write("Nhap so hang: ");
        int hang = 1;
        int cot = 1;
        while (!int.TryParse(Console.ReadLine(), out hang) || hang <= 0)
        {
            Console.Write("Gia tri khong hop le, vui long nhap lai so hang: ");
        }
        int[][] jagged = new int[hang][];
        for (int i = 0; i < jagged.Length ; i++)
        {
            Console.Write($"Nhap so cot cho hang {i+1}: ");
            while (!int.TryParse(Console.ReadLine(), out cot) || cot <= 0)
            {
                Console.Write($"Gia tri khong hop le, vui long nhap lai so cot cua hang {i+1}: ");
            }
            jagged[i] = new int[cot];
            Random rand = new Random();
            for (int j = 0; j < jagged[i].Length; j++)
            {
                jagged[i][j] = rand.Next(0, 100);
            }
        }
        Console.WriteLine("Mang jagged vua tao la: ");
        Console.WriteLine();
        for (int i = 0; i < jagged.Length; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write(jagged[i][j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        //Print the biggest number of each row and the largest number of the whole array.
        for (int i = 0; i <jagged.Length; i++)
        {
            Console.WriteLine($"So lon nhat cua hang {i+1} la: {maxrows(jagged[i])}");
        }
        Console.Write($"Gia tri lon nhat cua mang nay la: {biggest(jagged)}");
        Console.WriteLine();
        Console.WriteLine();
        //Sort values ascending of each row.
        for (int i = 0; i < jagged.Length; i++)
        {
            Console.WriteLine($"Hang {i+1} sau khi sap xep: {Sort(jagged[i])}");
        }
        Console.WriteLine();
        //Print items of the array that are prime.
        Console.Write($"Cac so nguyen to trong mang la: {snt(jagged)}");
        Console.WriteLine();
        Console.WriteLine();
        //Search and print all positions of a number(enter from the user).
        finds(jagged);

    }
    static int maxrows(int[] a)
    {
        int max = a[0];
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] > max)
            {
                max = a[i];
            }
        }
        return max;
    }
    static int biggest(int[][] a)
    {
        int max = a[0][0];
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[i].Length; j++)
            {
                if (a[i][j] > max)
                {
                    max = a[i][j];
                }
            }
        }
        return max;
    }
    static string Sort(int[] a)
    {
        Array.Sort(a);
        return string.Join(" ", a);
    }
    static string snt(int[][] a)
    {
        string result = "";
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[i].Length; j++)
            {
                if (IsPrime(a[i][j]))
                {
                    result += a[i][j] + " ";
                }
            }
        }
        return result;
    }
    static bool IsPrime(int number)
    {
        if (number == 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;
        for (int i = 3; i <= Math.Sqrt(number); i += 2)
        {
            if (number % i == 0) return false;
        }
        return true;
    }
    static string finds(int[][] a)
    {
        Console.Write("Nhap so can tim: ");
        int x = 0;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.Write("Gia tri khong hop le, vui long nhap lai so can tim: ");
        }
        string result = "";
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[i].Length; j++)
            {
                if (a[i][j] == x)
                {
                    result += $"({i+1},{j+1}) ";
                }
            }
        }
        if (result == "")
        {
            result = "Khong co vi tri nao";
        }
        else
        {
            result = "Vi tri cua so can tim la: " + result;
        }
        Console.WriteLine(result);
        return result;
    }
    static void ex2()
    //        The X company has 3 working groups; group 1 has 5 members, group 2 has 3 members, and group 3 has 6 members.The data stored for each member has an ID number, full name, and completed tasks.An ID identifies each member.
    //▸Select an appropriate data structure to save this info.Then, write functions to perform the following tasks:
    //1.Initialize an array with pre - assigned values ​​or values ​​entered from the keyboard.
    //2.Print a list of all members.
    //3.Print the information on a member when the ID is known.
    //4.Print the member with the highest number of completed tasks.
    //▸Create the main program with menus that allow you to select the tasks to be performed.
    ////Hint: create a jagged array to store these members in the form[id, [name, tasks]].
    {
        Console.WriteLine("Quan ly nhan vien");
        string[][] members = new string[3][];
        members[0] = new string[] { "1", "Nguyen Van A", "10" , "2", "Tran Thi B", "15" , "3", "Le Van C", "8" , "4", "Pham Thi D", "20" , "5", "Hoang Van E", "5" };
        members[1] = new string[] { "6", "Vu Thi F", "12" , "7", "Dang Van G", "18" , "8", "Bui Thi H", "7" };
        members[2] = new string[] { "9", "Do Van I", "25" , "10", "Ngo Thi K", "30" , "11", "Dinh Van L", "22" , "12", "Ly Thi M", "17" , "13", "Truong Van N", "19" , "14", "Phan Thi O", "14" };
        int choice = 0;
        do
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. In danh sach tat ca nhan vien");
            Console.WriteLine("2. Tim kiem nhan vien theo ID");
            Console.WriteLine("3. In nhan vien hoan thanh nhieu cong viec nhat");
            Console.WriteLine("4. Thoat");
            Console.Write("Nhap lua chon cua ban: ");
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
            {
                Console.Write("Lua chon khong hop le, vui long nhap lai: ");
            }
            switch (choice)
            {
                case 1:
                    printall(members);
                    break;
                case 2:
                    id(members);
                    break;
                case 3:
                    topworker(members);
                    break;
                case 4:
                    Console.WriteLine("Thoat chuong trinh");
                    break;
            }
        }
        while (choice != 4);
    }
    static void printall(string[][] a)
    {
        Console.WriteLine("Danh sach tat ca nhan vien: ");
        for (int i = 0; i < a.Length; i++)
        {
            Console.WriteLine($"Nhom {i + 1}:");
            for (int j = 0; j < a[i].Length; j += 3)
            {
                Console.WriteLine($"ID: {a[i][j]}, Ten: {a[i][j + 1]}, So cong viec hoan thanh: {a[i][j + 2]}");
            }
        }
        Console.WriteLine();
    }
    static void id(string[][] a)
    {
        Console.Write("Nhap ID can tim: ");
        string id = Console.ReadLine();
        bool found = false;
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[i].Length; j += 3)
            {
                if (a[i][j] == id)
                {
                    Console.WriteLine($"Thong tin nhan vien co ID {id}: Ten: {a[i][j + 1]}, So cong viec hoan thanh: {a[i][j + 2]}");
                    found = true;
                    break;
                }
            }
            if (found) break;
        }
        if (!found)
        {
            Console.WriteLine($"Khong tim thay nhan vien co ID {id}");
        }
        Console.WriteLine();
    }
    static void topworker(string[][] a)
    {
        string topName = "";
        string topId = "";
        int topTasks = -1;
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[i].Length; j += 3)
            {
                int tasks = int.Parse(a[i][j + 2]);
                if (tasks > topTasks)
                {
                    topTasks = tasks;
                    topName = a[i][j + 1];
                    topId = a[i][j];
                }
            }
        }
        Console.WriteLine($"Nhan vien hoan thanh nhieu cong viec nhat la: ID: {topId}, Ten: {topName}, So cong viec hoan thanh: {topTasks}");
        Console.WriteLine();
    }
}
