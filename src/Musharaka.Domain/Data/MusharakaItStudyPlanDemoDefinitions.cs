using System.Collections.Generic;
using System.Linq;
using Musharaka.Communities;
using Musharaka.Courses;

namespace Musharaka.Data;

/// <summary>
/// Static English demo content for the IT / Software Engineering study plan.
/// </summary>
public static class MusharakaItStudyPlanDemoDefinitions
{
    public static readonly IReadOnlyList<(string Code, string Name, string Description)> Courses =
    [
        ("CS101", "Introduction to Programming", "Variables, control flow, functions, and introductory debugging."),
        ("CS102", "Programming Fundamentals", "Functions, arrays, strings, and structured problem solving."),
        ("CS103", "Object-Oriented Programming", "Classes, encapsulation, inheritance, polymorphism, and design basics."),
        ("CS201", "Data Structures", "Arrays, linked lists, stacks, queues, trees, and hash-based structures."),
        ("CS202", "Algorithms", "Complexity analysis, sorting, searching, graphs, and dynamic programming."),
        ("CS301", "Database Systems", "Relational design, SQL, normalization, transactions, and indexing."),
        ("CS330", "Software Engineering", "Process models, teamwork, design principles, and delivery practices."),
        ("CS331", "Software Requirements Engineering", "Requirements elicitation, use cases, user stories, and SRS documentation."),
        ("CS332", "Software Design and Architecture", "Architectural styles, patterns, layering, and maintainable design."),
        ("CS333", "Software Testing", "Test levels, test design, automation basics, and defect reporting."),
        ("CS334", "Software Quality Assurance", "Verification, validation, quality metrics, and review practices."),
        ("CS350", "Operating Systems", "Processes, threads, scheduling, memory management, and synchronization."),
        ("CS351", "Computer Networks", "TCP/IP, DNS, HTTP, routing concepts, and network troubleshooting."),
        ("CS360", "Information Security", "Confidentiality, integrity, availability, cryptography, and secure coding."),
        ("CS370", "Web Development", "HTML, CSS, JavaScript, server-side development, and modern web APIs."),
        ("CS410", "Artificial Intelligence", "Search, knowledge representation, reasoning, and intelligent agents."),
        ("CS411", "Machine Learning", "Supervised and unsupervised learning, model evaluation, and feature engineering."),
        ("CS412", "Data Mining", "Preprocessing, pattern discovery, clustering, and association rules."),
        ("CS420", "Human-Computer Interaction", "Usability, UX research methods, prototyping, and accessibility."),
        ("CS499", "Graduation Project", "Capstone planning, implementation, documentation, and presentation.")
    ];

    public static readonly IReadOnlyList<(string Slug, string Name, string Description)> Tags =
    [
        ("programming", "Programming", "Core programming concepts and syntax."),
        ("variables", "Variables", "Data storage and naming in programs."),
        ("control-flow", "Control Flow", "Conditionals, loops, and branching."),
        ("debugging", "Debugging", "Finding and fixing program errors."),
        ("csharp", "C#", "Microsoft C# programming language."),
        ("dotnet", ".NET", "The .NET platform and ecosystem."),
        ("functions", "Functions", "Reusable blocks of code and parameters."),
        ("loops", "Loops", "Iteration constructs in programming."),
        ("arrays", "Arrays", "Fixed-size sequential collections."),
        ("pass-by-value", "Pass By Value", "Value versus reference parameter passing."),
        ("oop", "OOP", "Object-oriented programming principles."),
        ("encapsulation", "Encapsulation", "Hiding internal state behind interfaces."),
        ("inheritance", "Inheritance", "Deriving classes from base types."),
        ("polymorphism", "Polymorphism", "Shared interfaces with specialized behavior."),
        ("classes", "Classes", "Blueprint for creating objects."),
        ("data-structures", "Data Structures", "Organizing data for efficient access."),
        ("linked-lists", "Linked Lists", "Node-based sequential structures."),
        ("stacks", "Stacks", "Last-in-first-out data structure."),
        ("queues", "Queues", "First-in-first-out data structure."),
        ("trees", "Trees", "Hierarchical node-based structures."),
        ("binary-search-trees", "Binary Search Trees", "Ordered binary tree structures."),
        ("hash-tables", "Hash Tables", "Key-value lookup structures."),
        ("algorithms", "Algorithms", "Step-by-step computational procedures."),
        ("complexity", "Complexity", "Big-O time and space analysis."),
        ("sorting", "Sorting", "Ordering elements efficiently."),
        ("searching", "Searching", "Finding elements in collections."),
        ("graphs", "Graphs", "Vertices and edges for networked data."),
        ("dynamic-programming", "Dynamic Programming", "Optimal substructure and memoization."),
        ("sql", "SQL", "Structured Query Language for databases."),
        ("normalization", "Normalization", "Reducing redundancy in relational schemas."),
        ("erd", "ERD", "Entity-relationship diagram modeling."),
        ("transactions", "Transactions", "ACID properties and concurrency control."),
        ("indexing", "Indexing", "Speeding up database lookups."),
        ("database-design", "Database Design", "Schema design, keys, and relationships."),
        ("requirements", "Requirements", "Functional and non-functional needs."),
        ("uml", "UML", "Unified Modeling Language diagrams."),
        ("agile", "Agile", "Iterative software delivery practices."),
        ("design-patterns", "Design Patterns", "Reusable object-oriented design solutions."),
        ("software-engineering", "Software Engineering", "Engineering discipline for building software."),
        ("use-cases", "Use Cases", "Scenario-based requirement descriptions."),
        ("user-stories", "User Stories", "Short user-focused requirement statements."),
        ("srs", "SRS", "Software Requirements Specification documents."),
        ("architecture", "Architecture", "High-level system structure and decisions."),
        ("microservices", "Microservices", "Distributed service-oriented architecture."),
        ("solid", "SOLID", "Object-oriented design principles."),
        ("layering", "Layering", "Separating concerns into tiers."),
        ("testing", "Testing", "Verifying software behavior."),
        ("unit-testing", "Unit Testing", "Testing individual components in isolation."),
        ("integration-testing", "Integration Testing", "Testing combined modules together."),
        ("tdd", "TDD", "Test-driven development workflow."),
        ("quality-assurance", "Quality Assurance", "Processes ensuring product quality."),
        ("validation", "Validation", "Building the right product."),
        ("verification", "Verification", "Building the product right."),
        ("operating-systems", "Operating Systems", "OS kernels, processes, and resources."),
        ("processes", "Processes", "Program execution instances."),
        ("scheduling", "Scheduling", "CPU allocation among processes."),
        ("memory", "Memory", "RAM management and virtual memory."),
        ("concurrency", "Concurrency", "Parallel and concurrent execution."),
        ("networks", "Networks", "Computer networking fundamentals."),
        ("tcp-ip", "TCP/IP", "Internet protocol suite."),
        ("dns", "DNS", "Domain name resolution."),
        ("http", "HTTP", "Web request and response protocol."),
        ("security", "Security", "Protecting systems and data."),
        ("encryption", "Encryption", "Encoding data for confidentiality."),
        ("hashing", "Hashing", "One-way data fingerprinting."),
        ("authentication", "Authentication", "Verifying user identity."),
        ("owasp", "OWASP", "Common web application security risks."),
        ("html-css", "HTML & CSS", "Web markup and styling."),
        ("javascript", "JavaScript", "Client-side scripting for the web."),
        ("web-api", "Web API", "HTTP-based application interfaces."),
        ("aspnet", "ASP.NET", "Microsoft web application framework."),
        ("ai", "AI", "Artificial intelligence concepts."),
        ("machine-learning", "Machine Learning", "Learning patterns from data."),
        ("search-algorithms", "Search Algorithms", "Problem-space exploration techniques."),
        ("classification", "Classification", "Predicting discrete categories."),
        ("regression", "Regression", "Predicting continuous values."),
        ("overfitting", "Overfitting", "Models that memorize training noise."),
        ("data-mining", "Data Mining", "Discovering patterns in large datasets."),
        ("clustering", "Clustering", "Grouping similar data points."),
        ("association-rules", "Association Rules", "Frequent itemset relationships."),
        ("preprocessing", "Preprocessing", "Cleaning and transforming raw data."),
        ("hci", "HCI", "Human-computer interaction research."),
        ("usability", "Usability", "Ease of learning and use."),
        ("ux", "UX", "User experience design."),
        ("accessibility", "Accessibility", "Inclusive design for all users."),
        ("graduation-project", "Graduation Project", "Capstone project work."),
        ("documentation", "Documentation", "Technical writing for software."),
        ("capstone", "Capstone", "Final-year integrative project."),
        ("exam-prep", "Exam Prep", "Review strategies for assessments."),
        ("entity-framework", "Entity Framework", "EF Core ORM for .NET."),
        ("abp-framework", "ABP Framework", "Application framework for .NET.")
    ];

    public static readonly IReadOnlyList<DemoQuestionDefinition> Questions = BuildQuestions();

    public static readonly IReadOnlyList<DemoCommunityDefinition> Communities = BuildCommunities();

    public static readonly IReadOnlyList<DemoCourseResourceDefinition> CourseResources =
    [
        new("CS101", "CS101 Course Syllabus", "Weekly topics, labs, and grading policy.", "https://example.edu/cs101/syllabus", CourseResourceType.Url),
        new("CS201", "Visualgo Data Structures", "Interactive visualizations for common structures.", "https://visualgo.net/", CourseResourceType.Url),
        new("CS301", "SQLBolt Tutorials", "Hands-on SQL lessons with exercises.", "https://sqlbolt.com/", CourseResourceType.Url),
        new("CS330", "Agile Manifesto", "Foundational agile values and principles.", "https://agilemanifesto.org/", CourseResourceType.Url),
        new("CS332", "Martin Fowler Architecture Guide", "Introductory architecture articles.", "https://martinfowler.com/architecture/", CourseResourceType.Url),
        new("CS350", "OS Lecture Notes", "Processes, scheduling, and memory summary.", "https://example.edu/cs350/notes", CourseResourceType.Url),
        new("CS370", "MDN Web Docs", "Reference for HTML, CSS, and JavaScript.", "https://developer.mozilla.org/", CourseResourceType.Url),
        new("CS360", "OWASP Top Ten", "Most critical web application security risks.", "https://owasp.org/www-project-top-ten/", CourseResourceType.Url),
        new("CS411", "Google ML Crash Course", "Introductory machine learning concepts.", "https://developers.google.com/machine-learning/crash-course", CourseResourceType.Url),
        new("CS420", "Nielsen Usability Heuristics", "Ten principles for interaction design.", "https://www.nngroup.com/articles/ten-usability-heuristics/", CourseResourceType.Url),
        new("CS499", "Capstone Proposal Template", "Suggested outline for project proposals.", "https://example.edu/cs499/proposal-template", CourseResourceType.Url),
        new("CS202", "Big-O Cheat Sheet", "Common complexity classes with examples.", "https://example.edu/cs202/big-o", CourseResourceType.Url)
    ];

    public static readonly IReadOnlyList<DemoChatMessageDefinition> ChatMessages =
    [
        new("CS101", "Welcome everyone — introduce yourself and share what language you are practicing this week.", 3),
        new("CS101", "If you get stuck on a bug, post your error message in #questions with what you already tried.", 0),
        new("CS201", "Reminder: draw the memory layout when comparing arrays and linked lists.", 3),
        new("CS301", "Share your ER diagrams in #resources before the normalization workshop.", 1),
        new("CS330", "Our sprint review notes are in #resources — add your action items there.", 0),
        new("CS350", "Can someone explain context switching in plain language? I posted a thread in #questions.", 2),
        new("CS370", "Flexbox vs Grid — when do you pick one over the other for layouts?", 1),
        new("CS410", "I found a clear article on BFS vs DFS — link is in #resources.", 3),
        new("CS411", "Watch for overfitting on the lab dataset; keep a held-out validation split.", 3),
        new("CS499", "Milestone 1 drafts are due soon — ask in #questions if your scope is too broad.", 0)
    ];

    public static IReadOnlyList<string> GetAllQuestionTitles() =>
        Questions.Select(q => q.Title).Distinct().ToList();

    public static IReadOnlyList<string> GetAllCommunityNames() =>
        Communities.Select(c => c.Name).Distinct().ToList();

    private static IReadOnlyList<DemoQuestionDefinition> BuildQuestions()
    {
        return
        [
            Q("CS101", "How do I fix a null reference exception in C#?",
                "I keep getting a NullReferenceException when accessing a property on an object returned from a method. What is the safest way to prevent this?",
                ["csharp", "dotnet", "debugging"], 0,
                A("Check whether the object is null before using it. The null-conditional operator (?.) is a simple guard.", 1, true),
                A("Enable nullable reference types so the compiler warns you about possible null values.", 2, false)),
            Q("CS101", "What is the difference between compilation and interpretation?",
                "Our instructor mentioned both but I am confused about when each approach is used.",
                ["programming", "control-flow"], 1,
                A("Compilation translates the entire program to machine code before execution. Interpretation executes source code line by line through an interpreter.", 3, true)),
            Q("CS101", "How do I debug a program that runs but gives wrong output?",
                "My program compiles without errors but the results are incorrect. Where should I start?",
                ["debugging", "variables"], 2),

            Q("CS102", "What is the difference between pass-by-value and pass-by-reference?",
                "I am confused about how arguments are passed to functions in our assignments.",
                ["functions", "pass-by-value"], 0,
                A("Pass-by-value copies the value into the parameter. Changes inside the function do not affect the original variable unless you return and reassign.", 3, true)),
            Q("CS102", "When should I use a for loop versus a while loop?",
                "I know both syntaxes but I am not sure which is clearer for different problems.",
                ["loops", "control-flow"], 1,
                A("Use a for loop when the number of iterations is known upfront. Use while when the condition depends on runtime state that may change unpredictably.", 2, true)),
            Q("CS102", "How do I avoid off-by-one errors with arrays?",
                "I keep accessing index equal to array length. Any practical tips?",
                ["arrays", "debugging"], 2),

            Q("CS103", "What is encapsulation in object-oriented programming?",
                "The textbook defines it but I want a practical explanation with an example.",
                ["oop", "encapsulation", "classes"], 0,
                A("Encapsulation hides internal fields behind public methods or properties so invariants are enforced in one place.", 3, true)),
            Q("CS103", "When should I use inheritance versus composition?",
                "Both appear in our design examples and I am unsure which to choose.",
                ["inheritance", "oop", "design-patterns"], 1,
                A("Prefer composition when you want flexible behavior mixing. Use inheritance when there is a clear is-a relationship and shared interface.", 3, true)),
            Q("CS103", "What is polymorphism in simple terms?",
                "I understand the definition but not how it helps in real code.",
                ["polymorphism", "classes"], 2),

            Q("CS201", "How do I choose between an array and a linked list?",
                "For my assignment I need to justify my choice of structure.",
                ["arrays", "linked-lists", "data-structures"], 0,
                A("Arrays give O(1) indexed access but costly middle inserts. Linked lists excel at frequent inserts/deletes when indexing is rare.", 3, true)),
            Q("CS201", "When should I use a stack instead of a queue?",
                "I understand LIFO and FIFO but struggle to map them to problems.",
                ["stacks", "queues", "data-structures"], 1,
                A("Use a stack for undo/backtracking problems. Use a queue for fair ordering or breadth-first traversal.", 2, true)),
            Q("CS201", "What is the difference between a binary tree and a binary search tree?",
                "Both terms appear in the same chapter and I mix them up.",
                ["trees", "binary-search-trees"], 2,
                A("Every BST is a binary tree, but not every binary tree is a BST. A BST orders keys so left < parent < right.", 3, true)),

            Q("CS202", "How do I analyze the time complexity of nested loops?",
                "I can count iterations for simple loops but nested ones confuse me.",
                ["complexity", "algorithms", "loops"], 0,
                A("Multiply the iteration counts of each loop level. A loop of n containing a loop of n is O(n²) if work inside is O(1).", 3, true)),
            Q("CS202", "What is the difference between BFS and DFS?",
                "When should I pick one graph traversal over the other?",
                ["graphs", "searching", "algorithms"], 1,
                A("BFS explores level by level and finds shortest paths in unweighted graphs. DFS goes deep first and is useful for cycle detection and topological ideas.", 3, true)),
            Q("CS202", "Why is quicksort often faster than mergesort in practice?",
                "Both are O(n log n) average case but our benchmarks differ.",
                ["sorting", "complexity"], 2),

            Q("CS301", "What is the difference between 1NF, 2NF, and 3NF?",
                "Normalization rules feel abstract without a concrete example.",
                ["normalization", "database-design", "sql"], 1,
                A("1NF removes repeating groups. 2NF removes partial dependencies on part of a composite key. 3NF removes transitive dependencies on non-key columns.", 3, true)),
            Q("CS301", "When should I create an index in SQL?",
                "Indexes speed up queries but I heard they have trade-offs.",
                ["indexing", "sql", "database-design"], 0,
                A("Index columns used frequently in WHERE, JOIN, and ORDER BY clauses on large tables. Avoid over-indexing write-heavy tables.", 3, true)),
            Q("CS301", "How do foreign keys protect data integrity?",
                "I understand references but not what happens on delete or update.",
                ["database-design", "transactions", "sql"], 2,
                A("Foreign keys enforce that child rows reference existing parent keys and can restrict or cascade changes to prevent orphans.", 1, true)),

            Q("CS330", "What is the difference between functional and non-functional requirements?",
                "Our SRS template asks for both and I am unsure how to classify them.",
                ["requirements", "software-engineering", "srs"], 0,
                A("Functional requirements describe what the system does. Non-functional requirements describe quality attributes like performance, security, and usability.", 3, true)),
            Q("CS330", "What is the Agile manifesto in simple terms?",
                "We are moving from waterfall diagrams to agile ceremonies.",
                ["agile", "software-engineering"], 2,
                A("It prioritizes working software, customer collaboration, and responding to change over rigid plans and heavy documentation.", 3, true)),
            Q("CS330", "How do code reviews improve software quality?",
                "Our team started peer reviews and I want to participate effectively.",
                ["software-engineering", "quality-assurance"], 1),

            Q("CS331", "How do I write a use case correctly?",
                "I need to document actors, preconditions, and main flows for our project.",
                ["use-cases", "requirements", "srs"], 1,
                A("Name the actor and goal, list preconditions, write a main success scenario in numbered steps, then add extensions for alternate paths.", 3, true)),
            Q("CS331", "What is the difference between a user story and a requirement?",
                "Both appear on our product backlog board.",
                ["user-stories", "requirements", "agile"], 0,
                A("A user story is a short user-focused statement with acceptance criteria. A requirement is a formal system obligation, often with detailed constraints.", 2, true)),
            Q("CS331", "How do I validate requirements with stakeholders?",
                "We worry our SRS does not match what users actually need.",
                ["requirements", "validation", "srs"], 2),

            Q("CS332", "What is the difference between monolithic and microservice architecture?",
                "Our design course compares both styles but I need a concise summary.",
                ["architecture", "microservices", "layering"], 0,
                A("Monoliths deploy as one unit with simpler operations. Microservices split capabilities into independently deployable services with clearer boundaries but more operational complexity.", 3, true)),
            Q("CS332", "When should I apply the repository pattern?",
                "I see it in sample projects but I am unsure if our small app needs it.",
                ["design-patterns", "layering", "software-engineering"], 1,
                A("Use it when you want to decouple domain logic from persistence details and may swap data access implementations later.", 3, true)),
            Q("CS332", "What is the purpose of a layered architecture?",
                "Presentation, application, domain, and infrastructure layers are mentioned in class.",
                ["layering", "architecture", "solid"], 2),

            Q("CS333", "What is the difference between unit testing and integration testing?",
                "Our CI pipeline runs both and I want to know what each should cover.",
                ["unit-testing", "integration-testing", "testing"], 0,
                A("Unit tests isolate a small unit such as a method with mocks. Integration tests verify that combined components work together correctly.", 3, true)),
            Q("CS333", "What should a good test case include?",
                "We need to write test cases for our login module.",
                ["testing", "tdd"], 1,
                A("Include a clear name, arrange/setup, the action, expected result, and cleanup if needed. Cover both success and failure paths.", 2, true)),
            Q("CS333", "How do I decide what to mock in a unit test?",
                "I mocked everything and the test no longer reflects real behavior.",
                ["unit-testing", "tdd"], 2),

            Q("CS334", "What is the difference between verification and validation?",
                "Quality assurance slides use both terms interchangeably.",
                ["verification", "validation", "quality-assurance"], 1,
                A("Verification checks that you built the product correctly against specs. Validation checks that you built the right product for user needs.", 3, true)),
            Q("CS334", "What metrics are used to measure software quality?",
                "Our report asks for defect density and coverage but I need context.",
                ["quality-assurance", "testing"], 0,
                A("Common metrics include defect density, test coverage, escaped defects, mean time to repair, and customer-reported severity trends.", 3, true)),
            Q("CS334", "What is a defect life cycle?",
                "Bug reports move through several statuses in our tracker.",
                ["quality-assurance", "software-engineering"], 2),

            Q("CS350", "How does Round Robin scheduling work?",
                "Our professor mentioned a time quantum but I need a step-by-step explanation.",
                ["scheduling", "operating-systems", "processes"], 0,
                A("Each ready process gets a fixed time slice. When the quantum expires, the process moves to the back of the ready queue and the CPU is assigned to the next process.", 2, true)),
            Q("CS350", "What is the difference between a process and a thread?",
                "Both terms appear in the concurrency chapter.",
                ["processes", "concurrency", "operating-systems"], 1,
                A("A process has its own address space and resources. Threads within a process share memory but have independent execution contexts.", 3, true)),
            Q("CS350", "What is virtual memory?",
                "I understand RAM limits but not how virtual memory helps.",
                ["memory", "operating-systems"], 2),

            Q("CS351", "What is the difference between TCP and UDP?",
                "When would an application choose one transport protocol over the other?",
                ["tcp-ip", "networks", "http"], 0,
                A("TCP provides reliable ordered delivery with connection setup. UDP is lightweight and faster but does not guarantee delivery or ordering.", 3, true)),
            Q("CS351", "How does DNS resolution work at a high level?",
                "I type a URL and somehow the browser finds the server.",
                ["dns", "networks"], 1,
                A("The resolver checks local cache, then queries recursive and authoritative servers to map a hostname to an IP address.", 2, true)),
            Q("CS351", "What happens when I send an HTTP GET request?",
                "I want to connect the browser network tab to course concepts.",
                ["http", "networks", "web-api"], 2),

            Q("CS360", "What is the difference between hashing and encryption?",
                "Both transform data but serve different purposes in security.",
                ["hashing", "encryption", "security"], 0,
                A("Hashing is one-way fingerprinting for integrity checks. Encryption is reversible with a key to protect confidentiality.", 3, true)),
            Q("CS360", "What is SQL injection and how do I prevent it?",
                "Our lab demonstrated a vulnerable login form.",
                ["owasp", "security", "sql"], 1,
                A("SQL injection inserts malicious SQL through unsanitized input. Prevent it with parameterized queries and least-privilege database accounts.", 3, true)),
            Q("CS360", "What is multi-factor authentication?",
                "Our security policy requires MFA for student portals.",
                ["authentication", "security"], 2),

            Q("CS370", "How can I center a div using CSS?",
                "I need to center a card horizontally and vertically for my lab.",
                ["html-css", "javascript"], 2,
                A("Use Flexbox on the parent: display:flex; align-items:center; justify-content:center; with a defined height.", 0, true)),
            Q("CS370", "What is the difference between session and JWT authentication?",
                "Our web project must choose an authentication approach.",
                ["authentication", "aspnet", "web-api"], 0,
                A("Session auth stores state on the server with a session cookie. JWTs are self-contained tokens validated without server session storage.", 3, true)),
            Q("CS370", "When should I use server-side rendering versus client-side rendering?",
                "React and Razor Pages were both mentioned in lecture.",
                ["aspnet", "javascript", "web-api"], 1),

            Q("CS410", "What is the difference between AI and machine learning?",
                "CS410 introduces both terms in the first week.",
                ["ai", "machine-learning"], 0,
                A("AI is the broad goal of intelligent behavior. Machine learning is a subset that learns patterns from data rather than explicit rules.", 3, true)),
            Q("CS410", "What is a heuristic search algorithm?",
                "We studied A* but I am unsure what makes a heuristic admissible.",
                ["search-algorithms", "ai"], 1,
                A("Heuristic search uses an estimate to guide exploration. A* is admissible when the heuristic never overestimates the true cost to the goal.", 3, true)),
            Q("CS410", "What is knowledge representation?",
                "Expert systems were mentioned as an historical example.",
                ["ai", "software-engineering"], 2),

            Q("CS411", "What is overfitting in machine learning?",
                "My model scores perfectly on training data but poorly on validation.",
                ["overfitting", "machine-learning", "classification"], 0,
                A("Overfitting means the model memorized training noise. Reduce it with more data, regularization, simpler models, or cross-validation.", 3, true)),
            Q("CS411", "What is the difference between classification and regression?",
                "Both are supervised learning tasks but the outputs differ.",
                ["classification", "regression", "machine-learning"], 1,
                A("Classification predicts discrete labels such as spam or not spam. Regression predicts continuous values such as price or temperature.", 3, true)),
            Q("CS411", "How do I split data into train and validation sets?",
                "Our lab requires an 80/20 split but I want to understand why.",
                ["machine-learning", "preprocessing"], 2),

            Q("CS412", "What is association rule mining?",
                "Market basket analysis was the introductory example.",
                ["association-rules", "data-mining"], 0,
                A("It discovers frequent item co-occurrences such as customers who buy bread often buy milk, expressed as support and confidence.", 3, true)),
            Q("CS412", "What is the difference between clustering and classification?",
                "Both group data but I think one uses labels and one does not.",
                ["clustering", "classification", "data-mining"], 1,
                A("Classification learns from labeled examples to predict classes. Clustering finds groups in unlabeled data based on similarity.", 2, true)),
            Q("CS412", "Why is data preprocessing important before mining?",
                "Our dataset has missing values and inconsistent formats.",
                ["preprocessing", "data-mining"], 2),

            Q("CS420", "What is usability heuristic evaluation?",
                "Our HCI assignment asks us to inspect an interface with Nielsen heuristics.",
                ["usability", "hci", "ux"], 0,
                A("Experts review an interface against established heuristics such as visibility of status and error prevention, noting severity-rated issues.", 3, true)),
            Q("CS420", "What is the difference between UX and UI?",
                "Both roles appear on job postings and I want a clear distinction.",
                ["ux", "hci", "accessibility"], 1,
                A("UI focuses on visual and interactive elements. UX covers the entire user journey including research, information architecture, and satisfaction.", 2, true)),
            Q("CS420", "How do I run a simple usability test with five users?",
                "Our professor said five users find most major issues.",
                ["usability", "hci"], 2),

            Q("CS499", "How do I scope a graduation project proposal?",
                "My idea feels too large for one semester.",
                ["graduation-project", "capstone", "documentation"], 0,
                A("Define one primary research or engineering question, list deliverables with dates, identify risks, and cut features that are not essential to the core goal.", 3, true)),
            Q("CS499", "What should a final project documentation include?",
                "The rubric mentions abstract, design, implementation, and evaluation.",
                ["documentation", "graduation-project", "capstone"], 1,
                A("Include problem statement, requirements, architecture, implementation summary, test/evaluation results, limitations, and future work.", 3, true)),
            Q("CS499", "How do I prepare for the capstone presentation?",
                "We have ten minutes plus demos and I am nervous about timing.",
                ["capstone", "graduation-project", "documentation"], 2)
        ];
    }

    private static IReadOnlyList<DemoCommunityDefinition> BuildCommunities()
    {
        return
        [
            Community("CS101", "Be respectful. Explain your thinking when sharing code.", true, "", 3, [0, 1, 2],
                [Post("Welcome to Introduction to Programming", "Introduce yourself in #general and ask beginner questions in #questions.", "general")],
                [Res("C# Documentation", "https://learn.microsoft.com/dotnet/csharp/", "Official language reference.", CommunityResourceType.Link)]),
            Community("CS102", "Share small examples. Avoid posting full assignment solutions.", true, "", 3, [0, 1, 2],
                [Post("Programming Fundamentals study group", "Use #questions for syntax help and #resources for cheat sheets.", "general")],
                [Res("Loop patterns guide", "#", "Common for, while, and foreach patterns.", CommunityResourceType.Note)]),
            Community("CS103", "Discuss design choices, not just syntax.", true, "", 1, [0, 2, 3],
                [Post("OOP design discussions", "Post UML sketches in #resources when asking design questions.", "general")],
                [Res("SOLID summary", "#", "Quick reference for OOP design principles.", CommunityResourceType.Note)]),
            Community("CS201", "Draw structures before coding. Cite sources for algorithm claims.", true, "", 3, [0, 1, 2],
                [Post("Data Structures peer help", "Compare time complexity when recommending a structure.", "general"),
                 Post("Midterm review thread", "Share tricky stack/queue/tree problems in #questions.", "questions")],
                [Res("Visualgo", "https://visualgo.net/", "Interactive structure visualizations.", CommunityResourceType.Link)]),
            Community("CS202", "Show your complexity analysis steps.", true, "", 2, [0, 3],
                [Post("Algorithms study circle", "Post practice problems and approach outlines.", "general")],
                [Res("Big-O reference", "#", "Common complexities for sorting and searching.", CommunityResourceType.Note)]),
            Community("CS301", "Use sample schemas when explaining SQL.", true, "", 2, [0, 1, 3],
                [Post("Database Systems hub", "Share ER diagrams and normalization questions.", "general")],
                [Res("SQLBolt", "https://sqlbolt.com/", "Interactive SQL tutorials.", CommunityResourceType.Link),
                 Res("ERD template", "#", "Blank entity-relationship worksheet.", CommunityResourceType.Note)]),
            Community("CS330", "Keep sprint notes concise and actionable.", false, "SE-TEAM-2026", 0, [1, 3],
                [Post("Software Engineering team space", "Use join code SE-TEAM-2026. Post requirements drafts in #questions.", "general")],
                [Res("Agile manifesto", "https://agilemanifesto.org/", "Core agile values.", CommunityResourceType.Link)]),
            Community("CS331", "Requirements drafts should state actors and goals clearly.", true, "", 1, [0, 3],
                [Post("Requirements engineering support", "Share use case drafts for peer review.", "general")],
                [Res("Use case template", "#", "Actor, preconditions, main flow, extensions.", CommunityResourceType.Note)]),
            Community("CS332", "Discuss trade-offs, not only patterns by name.", true, "", 3, [0, 2],
                [Post("Architecture study group", "Compare monolith vs microservice trade-offs in #questions.", "general")],
                [Res("Architecture guide", "https://martinfowler.com/architecture/", "Introductory articles.", CommunityResourceType.Link)]),
            Community("CS333", "Include expected vs actual results in bug reports.", true, "", 2, [0, 1],
                [Post("Software Testing lab", "Share test case examples and edge cases.", "general")],
                [Res("Test case checklist", "#", "Arrange, act, assert template.", CommunityResourceType.Note)]),
            Community("CS334", "Link quality metrics to project goals.", true, "", 3, [1, 2],
                [Post("Quality assurance forum", "Discuss verification vs validation with examples.", "general")],
                [Res("Defect life cycle diagram", "#", "New, assigned, fixed, verified, closed.", CommunityResourceType.Note)]),
            Community("CS350", "Summarize papers before long discussion threads.", false, "OS-LAB-2026", 3, [1, 2],
                [Post("Operating Systems lab", "Private group — join code OS-LAB-2026.", "general")],
                [Res("Scheduling notes", "#", "FCFS, SJF, Round Robin comparison.", CommunityResourceType.Note)]),
            Community("CS351", "Label protocol layers when troubleshooting.", true, "", 1, [0, 2, 3],
                [Post("Computer Networks study hub", "Post packet tracer questions in #questions.", "general")],
                [Res("TCP/IP guide", "#", "Layer responsibilities and common ports.", CommunityResourceType.Note)]),
            Community("CS360", "Do not share exploit code — describe concepts safely.", true, "", 3, [0, 1],
                [Post("Information Security circle", "Discuss OWASP risks and mitigations.", "general")],
                [Res("OWASP Top Ten", "https://owasp.org/www-project-top-ten/", "Critical web risks.", CommunityResourceType.Link)]),
            Community("CS370", "Credit collaborators when sharing project links.", true, "", 2, [0, 1, 3],
                [Post("Web Development lab", "Share layout and API questions — demos go in #resources.", "general")],
                [Res("MDN Web Docs", "https://developer.mozilla.org/", "HTML, CSS, and JavaScript reference.", CommunityResourceType.Link)]),
            Community("CS410", "Explain concepts in plain language.", true, "", 3, [0, 2],
                [Post("Artificial Intelligence study circle", "Share search and reasoning examples.", "general")],
                [Res("AI glossary", "#", "Agent, heuristic, knowledge base terms.", CommunityResourceType.Note)]),
            Community("CS411", "Discuss datasets and evaluation metrics clearly.", true, "", 3, [0, 1],
                [Post("Machine Learning peers", "Share validation results, not just accuracy screenshots.", "general")],
                [Res("ML crash course", "https://developers.google.com/machine-learning/crash-course", "Introductory ML course.", CommunityResourceType.Link)]),
            Community("CS412", "Describe preprocessing steps when sharing results.", true, "", 1, [2, 3],
                [Post("Data Mining study group", "Post clustering and association rule questions.", "general")],
                [Res("Dataset preprocessing checklist", "#", "Handle missing values, scaling, encoding.", CommunityResourceType.Note)]),
            Community("CS420", "Be constructive when critiquing interfaces.", true, "", 0, [1, 2, 3],
                [Post("HCI usability forum", "Share heuristic evaluation findings and prototypes.", "general")],
                [Res("Usability heuristics", "https://www.nngroup.com/articles/ten-usability-heuristics/", "Nielsen's ten heuristics.", CommunityResourceType.Link)]),
            Community("CS499", "Keep scope realistic for one semester.", false, "CAPSTONE-2026", 0, [1, 2, 3],
                [Post("Graduation Project cohort", "Join code CAPSTONE-2026. Share milestones in #general.", "general"),
                 Post("Proposal feedback", "Post your problem statement for mentor feedback.", "questions")],
                [Res("Capstone proposal template", "#", "Suggested proposal outline.", CommunityResourceType.Note)])
        ];
    }

    private static DemoQuestionDefinition Q(
        string courseCode,
        string title,
        string body,
        string[] tagSlugs,
        int authorIndex,
        params DemoAnswerDefinition[] answers) =>
        new(courseCode, title, body, tagSlugs, authorIndex, answers);

    private static DemoAnswerDefinition A(string body, int authorIndex, bool isAccepted) =>
        new(body, authorIndex, isAccepted);

    private static DemoCommunityDefinition Community(
        string courseCode,
        string rules,
        bool isPublic,
        string joinCode,
        int ownerIndex,
        int[] memberIndices,
        DemoPostDefinition[] posts,
        DemoCommunityResourceDefinition[] resources) =>
        new(
            Name: CommunityNameForCourse(courseCode),
            CourseCode: courseCode,
            Description: $"Study community for {CourseNameForCode(courseCode)} students.",
            Rules: rules,
            IsPublic: isPublic,
            JoinCode: joinCode,
            OwnerIndex: ownerIndex,
            MemberIndices: memberIndices,
            Posts: posts,
            Resources: resources);

    private static DemoPostDefinition Post(string title, string body, string channel) =>
        new(title, body, channel);

    private static DemoCommunityResourceDefinition Res(
        string title,
        string url,
        string description,
        CommunityResourceType type) =>
        new(title, url, description, type);

    private static string CourseNameForCode(string courseCode) =>
        Courses.First(c => c.Code == courseCode).Name;

    public static string CommunityNameForCourse(string courseCode) =>
        $"{CourseNameForCode(courseCode)} Study Community";
}

public sealed record DemoQuestionDefinition(
    string CourseCode,
    string Title,
    string Body,
    string[] TagSlugs,
    int AuthorIndex,
    DemoAnswerDefinition[] Answers);

public sealed record DemoAnswerDefinition(
    string Body,
    int AuthorIndex,
    bool IsAccepted);

public sealed record DemoCommunityDefinition(
    string Name,
    string CourseCode,
    string Description,
    string Rules,
    bool IsPublic,
    string JoinCode,
    int OwnerIndex,
    int[] MemberIndices,
    DemoPostDefinition[] Posts,
    DemoCommunityResourceDefinition[] Resources);

public sealed record DemoPostDefinition(
    string Title,
    string Body,
    string ChannelName);

public sealed record DemoCommunityResourceDefinition(
    string Title,
    string Url,
    string Description,
    CommunityResourceType Type);

public sealed record DemoCourseResourceDefinition(
    string CourseCode,
    string Title,
    string Description,
    string Url,
    CourseResourceType Type);

public sealed record DemoChatMessageDefinition(
    string CourseCode,
    string Body,
    int AuthorIndex);
