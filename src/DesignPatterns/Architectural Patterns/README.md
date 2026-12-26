# Architectural Patterns
Architectural patterns organize how the parts of an application work together, such as how business logic reaches stored data. They are broader than the creational, structural and behavioral patterns, which focus on how individual classes and objects are created, composed and communicate.

[Repository](#repository)  
[Unit of Work](#unit-of-work)  
[CQRS](#cqrs)  

## Repository
Gives business code a collection-like way to load and save objects, hiding how they are stored.

## Unit of Work
Tracks the changes made during one business operation and saves them together, or not at all.

## CQRS
Command Query Responsibility Segregation uses separate models for changing data and for reading it.
