namespace Entity
{
    public class Analyst
    {
        private int analystId;
        private string firstName = string.Empty;
        private string lastName = string.Empty;
        private string email = string.Empty;

        public Analyst()
        {
        }

        public Analyst(int analystId, string firstName,
                       string lastName, string email)
        {
            this.AnalystId = analystId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
        }

        public int AnalystId
        {
            get
            {
                return analystId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid analyst ID");

                analystId = value;
            }
        }

        public string FirstName
        {
            get
            {
                return firstName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
                    throw new ArgumentException("Invalid first name");

                firstName = value;
            }
        }

        public string LastName
        {
            get
            {
                return lastName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
                    throw new ArgumentException("Invalid last name");

                lastName = value;
            }
        }

        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) ||
                    value.Length > 100)
                    throw new ArgumentException("Invalid email address");

                email = value;
            }
        }
    }
}