namespace trainStation_api.System.Exceptions
{
    public class ExceptionMessage
    {
        // LOCATION
        public const string LocationNotFoundException = "Locatia nu a fost gasita!";
        public const string LocationAlreadyExistException = "Locatia deja exista!";

        // TICKET
        public const string TicketNotFoundException = "Biletul nu a fost gasit!";
        public const string TicketAlreadyExistException = "Biletul deja exista!";

        // USER
        public const string UserNotFoundException = "Utilizatorul nu a fost gasit!";
        public const string UserAlreadyExistException = "Utilizatorul deja exista!";

        // TRAIN
        public const string TrainNotFoundException = "Trenul nu a fost gasit!";
        public const string TrainAlreadyExistException = "Trenul deja exista!";
    }
}
