namespace lab7
{
    /// 
    /// LAB 7: QUESTIONS AND OBSERVATIONS
    /// 
    /// 
    /// QUESTIONS:
    /// 
    /// 1. What are the benefits of using asynchronous operations (async and await) in a WinForms application,
    /// especially when dealing with tasks such as database queries or file I/O? How does it improve the
    /// user experience compared to synchronous operations?
    /// Answer:
    /// It keeps the app from freezing when doing slow tasks like loading data or reading a file. The user can still
    /// click around and use the form normally because those tasks run in the background instead of blocking everything.
    /// 
    /// 2. Explain how error handling works in asynchronous methods in C#. Provide an example of how you
    /// can catch and handle exceptions in an async method, and explain why proper error handling is
    /// important in event-driven applications.
    /// Answer:
    /// Exceptions in async methods are caught using try/catch/finally just like normal code. The finally block is
    /// important because it always runs, so buttons get re-enabled and the progress bar resets even if something fails.
    /// Without it, one error could leave the form stuck and completely unusable.
    /// 
    /// OBSERVATION:
    /// 
    /// Using async and await in Lab 7 made the app feel a lot smoother because it never freezes during search or file import.
    /// The error handling with separate catch blocks was helpful for showing the right message depending on what went wrong.
    /// The file import feature was also interesting because it logs each line in real time so the user always knows what's happening.
    /// 


    public class Lab7Answers
    {
        // This class is purely to hold the Lab 7 answers and observations for submission.
    }
}
