#include<stdio.h>
int main()
{
    int n, factorial=1;
    printf("enter a number=");
    scanf("%d",&n);
    int i=1;
    while(i<=n){
        factorial=factorial*i;
        printf("\nThe factorial of the number %d is=%d",i,factorial);
        i++;
    }
    
    return 0;
}