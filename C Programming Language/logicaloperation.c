#include<stdio.h>
void main()
{
    float a, b, c;
    printf("side 1=");
    scanf("%f", &a);
    printf("side2=");
    scanf("%f",&b);
    printf("side3=");
    scanf("%f",&c);
    ((a||b||c)!=0 && (a+b)>c && (b+c)>a && (a+c)>b)? printf("Triangle possible")  :  printf(" Triangle not possible");
    return 0;
}