#include<stdio.h>//print 1 to n using recursion.


// void num(int n){
//     if(n==0) return;
//     num(n-1);
//     printf("%d\n",n);
//     return;
// }

void num(int x,int n){
    if(x>n) return;
    printf("%d\n",x);
    num(x+1,n);
    return;


}



int main()
{
    int n; 
    printf("Enter a number=");
    scanf("%d ",&n);
    num(1,n);
    return 0;
}