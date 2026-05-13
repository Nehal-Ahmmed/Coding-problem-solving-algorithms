#include<stdio.h>//print sum 1 to n.

int sum(int n){
    if(n==0) return;
    int ans=n+sum(n-1);
   return ans;
}






int main(){




    int n;
    printf("Enter a number=");
    scanf("%d",&n);
    int s=sum(n);
    printf("the sum is =%d",s);
    return 0;
}