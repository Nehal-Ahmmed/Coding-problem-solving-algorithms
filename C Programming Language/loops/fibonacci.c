#include<stdio.h>//write a program to print the n th fibonacci number.
int main()
{
    int n,s=0;
    printf("enter a number=");
    scanf("%d", &n);
    int a=1, b=1;
    for(int i=1; i<=n-2; i++){
        s=a+b;
        a=b;
        b=s;
    }
    printf("the value is =%d",s);
    return 0;
}