#include<stdio.h>

int minimum(int a, int b){
    if(a<b) return a;
   
    else return b;
}


int main(){
   int n=4;
   for( int i=1; i<=2*n-1; i++ ){
    for(int j=1; j<=2*n-1; j++){
        int x=i;
        if(i>n) x=2*n-i;
        int y=j;
        if(j>n) y=2*n-j;
        int min;
       min= minimum(x,y);
       
       printf("%d ",min);
    }
    printf("\n");
   }
   return 0;
}
