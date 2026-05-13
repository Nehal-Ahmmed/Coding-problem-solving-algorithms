## 🟢 1. Why open?

In Kotlin, all classes are final by default (cannot be inherited).
This is opposite to Java, where classes are non-final unless you write final.

👉 If you want a class to be inherited, you must mark it with open.

So:

Use open → if you want inheritance.

Use final (default) → if you don’t want anyone to extend your class.

Use abstract → when you want inheritance but don’t allow direct instantiation/object creation

## 🟢 Notes:
1. parent => super class && </br>child => sub class
2. In Kotlin, all classes are final by default.
3. To allow inheritance, mark the parent with open, abstract, or interface.
4. A subclass calls the primary constructor of the superclass.
5. In Kotlin, methods and properties must also be marked open if you want them to be overridden.
6. Use override in the subclass.
7. You can call parent methods or properties using super.
8. Subclasses must call the parent constructor.
9. Can contain abstract (unimplemented) and non-abstract methods.
10.  Subclasses must override abstract methods.
11. Kotlin doesn’t support multiple inheritance of classes (same as Java).
12. But you can use interfaces.
13. Inheritance enables polymorphism: one reference type, many forms.
14. 

