This project will demostarte how to implement named instance dependency injection in .NET 8.0 using the built-in DI container.
If you are using 2 instance of the same service interface, you can use named instance DI to differentiate between them.
Note that named instance DI is not natively supported in .NET's built-in DI container, like autofac,unity  or others.
// It includes examples of registering and resolving named instances of services, allowing for more granular control over service lifetimes and configurations.
// The project is structured to showcase best practices and patterns for managing dependencies in a scalable and maintainable way.
// To run the project, ensure you have .NET 8.0 SDK installed and execute the following command in the terminal:
// Project type: Web API with C#
// Happy coding!