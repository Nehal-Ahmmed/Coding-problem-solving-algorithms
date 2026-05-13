#include<stdio.h>
int main()
{
    int n;
    printf("enter a number=");
    scanf("%d",&n);
    int a=0;
    for(int i=2; i<=n-1; i++){
        if(n%i==0){
            
            a=1;
            break;
        }
    }
    if(n==0) printf("this is not an integer");
    else if(n==1) printf("neither prime nor composite");
    else if(a==0) printf("prime number");
    else if(a==1) printf("composite number");
    return 0;
}