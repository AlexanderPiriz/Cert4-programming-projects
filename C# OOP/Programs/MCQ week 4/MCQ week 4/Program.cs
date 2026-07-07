using System;
using System.Collections.Generic;
using System.Threading;

class QuizProgram
{
    static void Main()
    {
        int score = 0; // Track user score
        int timeLimit = 120; // Time limit in seconds per question

        Console.WriteLine(" Welcome to the C# Loops, Switch, Arrays & Lists Quiz!\n");
        Console.WriteLine(" You have almost 2 minutes per question!\n");

        // List of questions and answers
        List<(string question, string[] options, string correctAnswer)> quizQuestions = new List<(string, string[], string)>
        {
            // Loops
            ("Which loop is used when the number of iterations is known in advance?",
                new string[] {"A) for", "B) while", "C) do-while", "D) foreach"}, "A"),

            ("What is the output of: for(int i = 0; i < 3; i++) { Console.Write(i); }",
                new string[] {"A) 123", "B) 012", "C) 0123", "D) 321"}, "B"),

            ("Which loop executes at least once even if the condition is false?",
                new string[] {"A) for", "B) while", "C) do-while", "D) foreach"}, "C"),
 
            // Switch Case
            ("What happens if a case in a switch statement does not end with 'break'?",
                new string[] {"A) Compilation error", "B) Fall-through to next case",
                             "C) Program terminates", "D) Only default executes"}, "B"),

            ("Which data types can be used in a switch statement in C#?",
                new string[] {"A) int, string, char", "B) float, double, decimal",
                             "C) bool, DateTime", "D) All of the above"}, "A"),
 
            // Arrays
            ("What is the default value of an uninitialized int array element?",
                new string[] {"A) null", "B) Undefined", "C) 0", "D) Garbage value"}, "C"),

            ("How do you find the length of an array 'arr' in C#?",
                new string[] {"A) arr.Length()", "B) arr.Count", "C) arr.Size", "D) arr.Length"}, "D"),
 
            // Lists
            ("Which namespace is required to use List<T> in C#?",
                new string[] {"A) System.Collection", "B) System.List", "C) System.Collections.Generic", "D) System.Data"}, "C"),

            ("Which method is used to add an element to a List in C#?",
                new string[] {"A) Append()", "B) Insert()", "C) Add()", "D) Push()"}, "C"),

            ("What will 'list.RemoveAt(2)' do in a List of integers?",
                new string[] {"A) Remove element at index 2", "B) Remove all occurrences of 2",
                             "C) Throw error", "D) Do nothing if 2 is not present"}, "A")
        };

        // Shuffle questions randomly
        Random rand = new Random();
        quizQuestions.Sort((a, b) => rand.Next(-1, 2));

        // Ask each question
        foreach (var quiz in quizQuestions)
        {
            Console.WriteLine($"\n {quiz.question}");
            foreach (var option in quiz.options)
            {
                Console.WriteLine(option);
            }

            Console.Write("Enter your answer (A, B, C, or D): ");

            // Start the timer
            bool answered = false;
            string userAnswer = "";
            Thread timerThread = new Thread(() =>
            {
                Thread.Sleep(timeLimit * 1000);
                if (!answered)
                {
                    Console.WriteLine("\n Time's up!");
                    userAnswer = "TIMEOUT"; // Mark as timeout
                }
            });
            timerThread.Start();

            userAnswer = Console.ReadLine()?.ToUpper();
            answered = true;
            timerThread.Join(); // Wait for the timer to complete

            // Check answer
            if (userAnswer == quiz.correctAnswer)
            {
                Console.WriteLine("✅ Correct!\n");
                score++;
            }
            else if (userAnswer == "TIMEOUT")
            {
                Console.WriteLine(" No answer given. Moving to the next question.\n");
            }
            else
            {
                Console.WriteLine($" Wrong! The correct answer is {quiz.correctAnswer}\n");
            }
        }

        // Display final score
        Console.WriteLine($"\n🎯 Quiz Over! Your Final Score: {score}/{quizQuestions.Count}");

        // Feedback based on score
        if (score == quizQuestions.Count)
        {
            Console.WriteLine("🌟 Excellent! You got everything right!");
        }
        else if (score >= quizQuestions.Count * 0.7)
        {
            Console.WriteLine("👍 Good job! You got most answers correct.");
        }
        else if (score >= quizQuestions.Count * 0.4)
        {
            Console.WriteLine("🙂 Keep practicing! You'll get better.");
        }
        else
        {
            Console.WriteLine("😢 Better luck next time! Keep learning.");
        }
    }
}