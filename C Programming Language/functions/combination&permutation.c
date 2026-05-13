#include<stdio.h>  

int fact(int a){
    int afact=1;

for (int i=1; i<=a; i++){
    afact=afact*i;
}

return afact;
}

int main()
{
    int n;
 
    scanf("%d",&n);
      int r;

    scanf("%d",&r);

    int nfact= fact(n);
    int rfact=fact(r);
    int nrfact=fact(n-r);
    int nCr=nfact/(rfact*nrfact);
    printf("nCr is=%d ",nCr);
    return 0;
    
}