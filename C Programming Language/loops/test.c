#include<stdio.h>
int main(){
    int n;
    scanf("%d",n);
    int temp;
    int rev_num=0;
    while (n!=0)
    {
        temp=n%10;
        n=n/10;
        rev_num=rev_num*10+temp;

    }
    printf("%d",rev_num);
    
}