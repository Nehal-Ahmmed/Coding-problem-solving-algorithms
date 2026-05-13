#include <stdio.h>//some of all the even digits of a given number.
int main()
{
    int n;
    int p;
    int x=0;
    printf("Enter a number=");
    scanf("%d",&n);
    while(n>0){ 
        p=n%10;
        if(p%2==0 && p!=0){
           x=x+p;
        }
        
        n=n/10;
    }
    printf("sum=%d",x);
    return 0;
} 
