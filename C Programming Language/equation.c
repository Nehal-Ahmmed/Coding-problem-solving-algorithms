#include<stdio.h>
#include<math.h>
main()
{
    long int x, fx;
    printf("Enter the value of x=");
    scanf("%ld",&x);
    fx= pow(x, 4)+ 5*x - 3;
    printf("The value is =%ld", fx);
    return 0;
}