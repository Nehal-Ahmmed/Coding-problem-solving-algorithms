#include<stdio.h>
int main()
{
    int n, factorial=1;
    printf("enter a number=");
    scanf("%d",&n);
    int i=1;
    while(i<=n){
        factorial=factorial*i;
        i++;
    }
    printf("The factorial of the number is=%d",factorial);
    return 0;
}