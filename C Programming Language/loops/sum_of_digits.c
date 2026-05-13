#include<stdio.h>
int main()
{
    int p;
    int n;
    int x=0;
    printf("Enter a number=");
    scanf("%d",&n);
    while(n>0){ 
        p=n%10;
        x=x+p;
        n=n/10;
    }
    printf("sum=%d",x);
    return 0;
} 