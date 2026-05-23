namespace lab8
{
    /// 
    /// LAB 8: QUESTIONS AND OBSERVATIONS
    /// 
    /// 
    /// QUESTIONS:
    /// 
    /// 1. How does API integration extend the functionality of your application?
    /// Answer:
    /// It allows the application to access real-time data from external sources without having to store all that information locally.
    /// For example, using the Google Books API lets the app search a massive catalog of books that would be impossible to maintain in our own database.
    /// 
    /// 2. How can you handle errors and timeouts when making API calls?
    /// Answer:
    /// You can use try-catch blocks around the API call to catch exceptions like HttpRequestException or TaskCanceledException.
    /// In the catch block, you can show a friendly message explaining that the network is down or the book wasn't found, rather than crashing the app.
    /// 
    /// OBSERVATION:
    /// 
    /// Integrating the Google Books API was a great way to see how WinForms can communicate with external web services.
    /// Using HttpClient asynchronously ensured the UI didn't freeze while waiting for the network response.
    /// Adding pagination for the author search was important because APIs often return too many results to display at once.
    /// Proper error handling made the app feel much more resilient when dealing with invalid inputs or network issues.
    /// 


    public class Lab8Answers
    {
        // This class is purely to hold the Lab 8 answers and observations for submission.
    }
}
