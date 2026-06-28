//  --  A  --  Variant of Ex-1
// int arraySize = 10;
// int[] myArray = new int[arraySize];

// int max = myArray[0];
// int min = myArray[0];
// int sum = 0;
// int even = 0;
// int odd = 0;

// for (int i = 0; i < arraySize; i++)
// {
//     myArray[i] = i;
// }

// for (int i = 0; i < arraySize; i++)
// {
//     if (myArray[i] > max)
//     {
//         max = myArray[i];
//     }

//     if (myArray[i] < min)
//     {
//         min = myArray[i];
//     }

//     if (myArray[i] % 2 == 0)
//     {
//         even++;
//     }
//     else
//     {
//         odd++;
//     }

//     sum += myArray[i];
// }

// double average = (double)sum / arraySize;

// Console.Write("Array: ");

// for (int i = 0; i < arraySize; i++)
// {
//     Console.Write(myArray[i] + " ");
// }

// Console.WriteLine();
// Console.WriteLine("Max: " + max);
// Console.WriteLine("Min: " + min);
// Console.WriteLine("Sum: " + sum);
// Console.WriteLine("Average: " + average);
// Console.WriteLine("Even numbers: " + even);
// Console.WriteLine("Odd numbers: " + odd);

// --  B  --  Variant of Ex-1

//int arraySize = 10;
//int[] myArray = new int[arraySize];

//for (int i = 0; i < arraySize; i++)
//{
//    myArray[i] = i;
//}

//Console.Write("Array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(myArray[i] + " ");
//}
//int sum = myArray.Sum(x => x);
//Console.WriteLine();
//Console.WriteLine("Sum: " + sum);
//double average = myArray.Average(x => x);
//Console.WriteLine("Average: " + average);
//int even = myArray.Count(x => x % 2 == 0);
//Console.WriteLine("Even numbers: " + even);
//int odd = myArray.Count(x => x % 2 == 1);
//Console.WriteLine("Odd numbers: " + odd);
//int max = myArray.Max();
//Console.WriteLine("Max: " + max);
//int min = myArray.Min();
//Console.WriteLine("Min: " + min);

// --  A  --  Variant of Ex-2

//int arraySize = 15;
//int[] myArray = new int[arraySize];
//Random random = new Random();

//int pos = 0;
//int neg = 0;
//int zero = 0;
//int max_index = 0;

//for (int i = 0; i < arraySize; i++)
//{
//    myArray[i] = random.Next(-15, 16);
//}

//Console.Write("Array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(myArray[i] + " ");
//}

//for (int i = 0; i < arraySize; i++)
//{
//    if (myArray[i] > myArray[max_index])
//    {
//        max_index = i;
//    }

//    if (myArray[i] < 0)
//    {
//        myArray[i] = 0;
//        neg++;
//    }
//    else if (myArray[i] == 0)
//    {
//        zero++;
//    }

//    else
//    {
//        pos++;
//    }
//}
//Console.WriteLine();
//Console.Write("Modified Array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(myArray[i] + " ");
//}

//Console.WriteLine();
//Console.WriteLine("Positive numbers: " + pos);
//Console.WriteLine("Negative numbers: " + neg);
//Console.WriteLine("Zero numbers: " + zero);
//Console.WriteLine("Index of maximum element: " + max_index);
//Console.WriteLine();

// --  B  --  Variant of Ex-2

// int arraySize = 15;
// int[] myArray = new int[arraySize];
// Random random = new Random();

// int pos = 0;
// int neg = 0;
// int zero = 0;

// for (int i = 0; i < arraySize; i++)
// {
//     myArray[i] = random.Next(-15, 16);
// }

// Console.Write("Array: ");
// for (int i = 0; i < arraySize; i++)
// {
//     Console.Write(myArray[i] + " ");
// }
// Console.WriteLine();

// for (int i = 0; i < arraySize; i++)
// {
//     if (myArray[i] < 0)
//     {
//         myArray[i] = 0;
//         neg++;
//     }

//     else if (myArray[i] == 0)
//     {
//         zero++;
//     }

//     else
//     {
//         pos++;
//     }
// }
// int max_index = Array.IndexOf(myArray, myArray.Max());
// Console.Write("Modified Array: ");
// for (int i = 0; i < arraySize; i++)
// {
//     Console.Write(myArray[i] + " ");
// }
// Console.WriteLine();
// Console.WriteLine("Positive numbers: " + pos);
// Console.WriteLine("Negative numbers: " + neg);
// Console.WriteLine("Zero numbers: " + zero);
// Console.WriteLine("Index of maximum element: " + max_index);
// Console.WriteLine();

// --  A  --  Variant of Ex-3

//int arraySize = 10;
//int first_element_1 = 0;

//int[] array = new int[arraySize];
//int[] temp = new int[arraySize];

//for (int i = 0; i < arraySize; i++)
//{
//    array[i] = i;
//}
//first_element_1 = array[0];
////
//Console.Write("Array: ");
//for (int i = 0; i < arraySize; i++)
//{  
//    Console.Write(array[i] + " "); 
//}
//Console.WriteLine();
//Console.WriteLine("First element: " + first_element_1);
//Console.WriteLine();

////
//for ( int i = 0; i < arraySize; i++)
//{
//    temp[i] = array[i];
//}
////
//int firstElement = array[0];
//for (int i = 0; i < arraySize; i++)
//{
//    array[i] = temp[arraySize - 1 - i];
//}
//int first_element_2 = array[0];
//Console.Write("Modified array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(array[i] + " ");
//}
//Console.WriteLine();
//Console.WriteLine("First element: " + first_element_2);
//Console.WriteLine();

//if (first_element_1 == first_element_2)
//{
//    Console.WriteLine("The first element is the same after modification.");
//}
//else
//{
//    Console.WriteLine("The first element is different after modification.");
//}

// --  B  --  Variant of Ex-3

//int arraySize = 10;
//int[] array = new int[arraySize];

//int first_element_1 = 0;
//int first_element_2 = 0;

//for (int i = 0; i < arraySize; i++)
//{
//    array[i] = i;
//}
//first_element_1 = array[0];
//Console.Write("Array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(array[i] + " ");
//}
//Console.WriteLine();

//Array.Reverse(array);
//first_element_2 = array[0];
//Console.Write("Modified array: ");
//for (int i = 0; i < arraySize; i++)
//{
//    Console.Write(array[i] + " ");
//}
//Console.WriteLine();

//if (first_element_1 == first_element_2)
//{
//    Console.WriteLine("The first element is the same after modification.");
//}
//else
//{
//    Console.WriteLine("The first element is different after modification.");
//}

//Console.WriteLine("First element before modification: " + first_element_1);
//Console.WriteLine("First element after modification: " + first_element_2);
//Console.WriteLine();
