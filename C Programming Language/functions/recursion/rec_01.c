#include<stdio.h>//print n to 1  using recursion.

void num(int n){
    if(n==0) return;
    printf("%d\n",n);
    num(n-1);
    return;
}

int main()
{
    int n; 
    printf("Enter a number=");
    scanf("%d ",&n);
    num(n);
   
    return 0;
}