#include<stdio.h>
int main()
{
    printf("Enter Dividend=");
    int a;
    scanf("%d", &a);
    printf("Enter divisor=");
    int b;
    scanf("%d", &b);
    /*int quotient;
    quotient= a/b;
    float remainder;
    remainder= a - b*quotient;
    printf("The remainder is= %f",remainder);*/
    int r;
    r=a%b;
    printf("The remainder when %d is divided by %d is=%d",a,b,r);
    return 0;
}