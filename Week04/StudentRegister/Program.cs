using System;

namespace StudentRegister
{
    /// <summary>
    /// Represents a method that handles mark-added notifications for a student.
    /// </summary>
    /// <param name="msg">The notification message describing the added mark.</param>
    public delegate void MarkHandler(string msg);

    /// <summary>
    /// Represents an academic course code and its credit value.
    /// </summary>
    public readonly struct CourseCode
    {
        /// <summary>
        /// Gets the alphanumeric code of the course (for example, <c>CPE317</c>).
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the number of credits assigned to the course.
        /// </summary>
        public int Credits { get; }

        /// <summary>
        /// Initializes a new <see cref="CourseCode"/> value.
        /// </summary>
        /// <param name="code">The course code.</param>
        /// <param name="credits">The positive credit count for the course.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="code"/> is empty or whitespace.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="credits"/> is not positive.</exception>
        public CourseCode(string code, int credits)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Course code cannot be empty.", nameof(code));
            }

            if (credits <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(credits), "Credits must be greater than zero.");
            }

            Code = code;
            Credits = credits;
        }

        /// <summary>
        /// Returns a formatted string containing the course code and credits.
        /// </summary>
        /// <returns>A readable representation of the course.</returns>
        public override string ToString() => $"{Code} ({Credits} credits)";
    }

    /// <summary>
    /// Represents a generic person in the register. Cannot be instantiated directly.
    /// </summary>
    public abstract class Person
    {
        /// <summary>
        /// Backing field storing the person's name.
        /// </summary>
        protected string name;

        /// <summary>
        /// Protected identifier shared with derived classes.
        /// </summary>
        protected int id;

        /// <summary>
        /// Gets the person's name.
        /// </summary>
        public string Name => name;

        /// <summary>
        /// Initializes a new instance of a class derived from <see cref="Person"/>.
        /// </summary>
        /// <param name="name">The person's name.</param>
        /// <param name="id">The person's numeric identifier.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is empty or whitespace.</exception>
        protected Person(string name, int id)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            }

            this.name = name;
            this.id = id;
        }

        /// <summary>
        /// Prints a description of the person to the console.
        /// </summary>
        public abstract void Describe();
    }

    /// <summary>
    /// Represents a student with a validated mark, course information, and mark-added event notifications.
    /// </summary>
    public class Student : Person
    {
        /// <summary>
        /// Occurs exactly once whenever a valid mark (0-100) is assigned to <see cref="Mark"/>.
        /// </summary>
        public event MarkHandler? OnMarkAdded;

        /// <summary>
        /// Gets the course associated with the student.
        /// </summary>
        public CourseCode Course { get; }

        /// <summary>
        /// Gets or sets the student's mark. Only values between 0 and 100 (inclusive) are accepted.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the assigned value is less than 0 or greater than 100.</exception>
        public int Mark
        {
            get;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Mark must be between 0 and 100.");
                }

                field = value;
                OnMarkAdded?.Invoke($"{name} (ID: {id}) received mark {field} in {Course.Code}.");
            }
        }

        /// <summary>
        /// Initializes a new <see cref="Student"/> instance by calling the base <see cref="Person"/> constructor.
        /// </summary>
        /// <param name="name">The student's full name.</param>
        /// <param name="id">The student's ID number.</param>
        /// <param name="course">The course code and credits for the student.</param>
        public Student(string name, int id, CourseCode course)
            : base(name, id)
        {
            Course = course;
        }

        /// <summary>
        /// Prints the student's name, ID, course, and current mark.
        /// </summary>
        public override void Describe()
        {
            Console.WriteLine($"Student: {name} | ID: {id} | Course: {Course} | Mark: {Mark}");
        }
    }

    /// <summary>
    /// Entry point for the Student Register console application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Runs the student register demonstration.
        /// </summary>
        public static void Main()
        {
            // Person is abstract, so the following line would cause a compile-time error:
            // Person p = new Person("Test", 100);

            CourseCode cpe317 = new CourseCode("CPE317", 4);

            // 1. Create 2 students
            Student student1 = new Student("Ali Yilmaz", 101, cpe317);
            Student student2 = new Student("Ayse Demir", 102, cpe317);

            // 2. Subscribe to OnMarkAdded event
            student1.OnMarkAdded += HandleMarkAdded;
            student2.OnMarkAdded += HandleMarkAdded;

            // 3. Add valid marks (event fires once per valid mark)
            student1.Mark = 85;
            student2.Mark = 94;

            // Demonstrate validation rejecting out-of-range marks (event does NOT fire)
            try
            {
                student1.Mark = 120;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"[Rejected] {ex.Message}");
            }

            try
            {
                student2.Mark = -5;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"[Rejected] {ex.Message}");
            }

            // 4. Print student descriptions via overridden Describe()
            Console.WriteLine("\n--- Student Register ---");
            Person[] register = { student1, student2 };
            foreach (Person person in register)
            {
                person.Describe();
            }
        }

        private static void HandleMarkAdded(string msg)
        {
            Console.WriteLine($"[Event] {msg}");
        }
    }
}
