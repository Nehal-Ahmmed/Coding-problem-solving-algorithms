#include<stdio.h>//to calculate the nth fibonacci number .

int fibo(int n){
    if(n==1 || n==2) return 1;
//     int ans1=fibo(n-1);
//    int ans2=fibo(n-2);
//    int ans=ans1+ans2;
//     return ans;
return fibo(n-1)+fibo(n-2);}


int main(){
    int n;
    printf("Enter a number=");
    scanf("%d",&n);
    printf("%d ",fibo(n));
    return 0; 


    
}