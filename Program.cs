// Program: Cybersecurity Chatbot with AI Voice
// Author: Kago
// Student Number: ST10450310
// Description: This chatbot interacts with users using SpeechSynthesizer for voice-based communication.

using System;
using System.Speech.Synthesis; // Required for AI Voice (Text-to-Speech)

class Program
{
    static SpeechSynthesizer synthesizer = new SpeechSynthesizer(); // Initialize SpeechSynthesizer

    static void Main()
    {
        // Set voice settings
        synthesizer.Rate = 1; // Adjust speed (-10 to 10)
        synthesizer.Volume = 100; // Set volume (0-100)

        // Task 1: Display ASCII Art Logo
        DisplayAsciiArt();

        // Task 2: Ask for the User's Name
        Console.Write("Please enter your name: ");
        string userName = Console.ReadLine();

        // Task 3: Greet the User with their Name
        GreetUser(userName);

        // Task 4: Display Available Questions (only once)
        DisplayQuestions();

        // Task 5: Start Chatbot Interaction
        StartChatbot(userName);
    }

    // Task 1: Display ASCII Art Logo
    static void DisplayAsciiArt()
    {
        Console.WriteLine(@"
  _  __        _       
 | |/ /  _ _ | |  __ 
 | ' /  / _` || | / _ \
 | . \ | (| || ||  _/
 ||\\ \_,||| \__|
        KAGOSELE        
        ");
    }

    // Task 2: Greet the User
    static void GreetUser(string userName)
    {
        string greeting = $"Hello, {userName}! Welcome to the Cybersecurity Chatbot.";
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(greeting);
        Console.ResetColor();
        synthesizer.Speak(greeting); // Speak the greeting
    }

    // Task 3: Display Available Questions (Only Once)
    static void DisplayQuestions()
    {
        Console.WriteLine("\nHere are some cybersecurity topics you can ask about:");
        Console.WriteLine("- How are you?");
        Console.WriteLine("- What is phishing?");
        Console.WriteLine("- What is malware?");
        Console.WriteLine("- What is ransomware?");
        Console.WriteLine("- What is two-factor authentication?");
        Console.WriteLine("- What is a firewall?");
        Console.WriteLine("\nType your question or type 'exit' to leave.");
    }

    // Task 4: Start Chatbot Interaction
    static void StartChatbot(string userName)
    {
        bool isRunning = true; // Variable to control chatbot loop

        while (isRunning)
        {
            Console.Write("\nYour question: ");
            synthesizer.Speak("Please ask a cybersecurity-related question.");

            // Get user input
            string userInput = Console.ReadLine().ToLower();

            // Exit the chatbot
            if (userInput == "exit")
            {
                string farewell = $"Goodbye, {userName}! Stay safe online.";
                Console.WriteLine(farewell);
                synthesizer.Speak(farewell);
                isRunning = false; // Stop chatbot loop
            }
            // Answer common cybersecurity questions
            else if (userInput.Contains("how are you"))
            {
                Respond("I'm doing great! Ready to help you with cybersecurity tips.");
            }
            else if (userInput.Contains("what is phishing"))
            {
                Respond("Phishing is a cyberattack where attackers try to steal sensitive information by pretending to be a trusted entity.");
            }
            else if (userInput.Contains("what is malware"))
            {
                Respond("Malware is malicious software that can harm, steal data, or gain unauthorized access to a computer system.");
            }
            else if (userInput.Contains("what is ransomware"))
            {
                Respond("Ransomware is a type of malware that encrypts files and demands payment for their release.");
            }
            else if (userInput.Contains("what is two-factor authentication"))
            {
                Respond("Two-factor authentication (2FA) is a security process that requires users to provide two different forms of authentication before accessing an account.");
            }
            else if (userInput.Contains("what is a firewall"))
            {
                Respond("A firewall is a security system that monitors and controls incoming and outgoing network traffic based on predetermined security rules.");
            }
            else
            {
                Respond("Sorry, I don't understand that question. Can you rephrase?");
            }
        }
    }

    // Task 5: Speak and Display Response
    static void Respond(string message)
    {
        Console.WriteLine(message);
        synthesizer.Speak(message);
    }
}