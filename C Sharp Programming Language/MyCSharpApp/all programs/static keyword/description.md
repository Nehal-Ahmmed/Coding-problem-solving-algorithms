## What does static mean?
    In C#, static means:

    1.  The member belongs to the class itself, not to  any specific object (instance).

    2.  You don’t need to create an object to use it.

    3.  There is only one copy in memory shared by all objects.

## Where can we use static?
    1.  Static variables (fields)

        # Hold data common to all objects.

            Example: keeping track of how many objects have been created.

    2.  Static methods

        #Belong to the class, not to objects.

        #Cannot access non-static (instance) members directly.

    3.  Static classes

        # A class that can only contain static members.

        # Cannot be instantiated (no objects).

            Example: Math class in C#.

    4.  Static constructors

        # Run only once when the class is first accessed.

        # Used to initialize static fields.



