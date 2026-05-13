#include<stdio.h>//print a to the power b.
 
//  int factor(int a,int b){
//     int f=1;
//     for (int i=1; i<=b; i++){
//         f=f*a;
//     }
//     return f;
//  }

int factor(int a, int b){
    if(b==0) return 1;
    return a*factor(a,b-1);
}

int main(){




    int a;
    printf("Enter the base value=");
    scanf("%d",&a);

    int b;
    printf("Enter the base value=");
    scanf("%d",&b);

    int f=factor(a,b);
    printf("a to the power b is =%d",f);
    return 0;
}