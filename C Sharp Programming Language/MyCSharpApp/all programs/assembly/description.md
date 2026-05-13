## Assemblies
    ## The Fundamental Unit of Deployment.
    An assembly is the .NET term for a compiled code library. It's the smallest unit of code that can be versioned, deployed, and secured.

    ##  It has the file extension .exe (executable, has a Main method) or .dll (Dynamic Link Library, a code library).

    ## Think of it as a logical "package" or "module" for your code.


## What's Inside an Assembly?
An assembly is more than just your code. It's a self-describing package containing:

    1.  Intermediate Language (IL) Code: Your C# code is compiled into this CPU-agnostic language. The .NET runtime (CLR) compiles this IL into native machine code at runtime (Just-In-Time compilation).

    2. Metadata:

        ## Manifest: The "table of contents." It contains the assembly's name, version number, culture, list of all files in the assembly, and most importantly, a list of all other assemblies it depends on (references).

        ## Type Metadata: Information about all the types (classes, interfaces, etc.) defined in the assembly.

