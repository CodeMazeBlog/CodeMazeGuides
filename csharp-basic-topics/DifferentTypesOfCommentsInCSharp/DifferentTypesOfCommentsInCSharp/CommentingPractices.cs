namespace DifferentTypesOfCommentsInCSharp
{
    public static class CommentingPractices
    {
        // The comments in this method are bad on purpose: they only repeat the code.
        public static void PrintMessagesWithBadComments()
        {
            var messages = new List<string> { "Hello", "Goodbye" };
            var value = 5;

            // add ten
            value = value + 10;

            int i; // i is a counter

            // looping through messages
            for (i = 0; i < messages.Count; ++i)
            {
                Console.WriteLine(messages[i]);
            }
        }

        public static void PrintMessagesWithoutComments()
        {
            var messages = new List<string> { "Hello", "Goodbye" };
            var value = 5;

            value += 10;

            foreach (var message in messages)
            {
                Console.WriteLine(message);
            }
        }

        public static decimal RoundInvoiceAmount()
        {
            var amount = 0.125m;

            // Our invoices round half a cent up.
            // By default, Math.Round() would round it to the nearest even cent.
            var rounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

            return rounded;
        }
    }
}
