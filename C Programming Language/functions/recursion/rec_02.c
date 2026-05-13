#include<stdio.h>//print good morning n times using recursion.

void greeting( int n){
    if(n==0) return;
    printf("Good morning.\n");
    greeting(n-1);
    return;
}
int main()
{
    int n; 
    printf("Enter a number=");
    scanf("%d ",&n);
    void greeting();
    greeting(n);
    return 0;
}