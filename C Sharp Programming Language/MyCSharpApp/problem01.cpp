#include<iostream>
using namespace std;

void SD(int arr[],int n,int D){
    cout<<"SD"<<endl;
    for(int i=0; i<n; i++){
        arr[i]=arr[i]+D;
    }
}


void MD(int arr[],int n,int D){
    cout<<"MD"<<endl;
    for(int i=0; i<n; i++){
        arr[i]=arr[i]*D;
    }
}

void DK(int arr[],int n,int K){
    cout<<"DK"<<endl;
    for(int i=0; i<n; i++){
        arr[i]=arr[i]/K;
    }
}

void PYZ(int arr[],int Y,int Z){
    cout<<"PYZ"<<endl;
    int temp=arr[Y];
    arr[Z]=arr[Y];
    arr[Y]=temp;
}

void R(int arr[],int n){
    cout<<"R"<<endl;
    for(int i=0,j=n-1; i/2<n; i++){
    int temp=arr[i];
    arr[i]=arr[j];
    arr[j]=temp;
    }
}

void display(int arr[], int n){
    for(int i=0; i<n; i++){
        cout<<arr[i]<<" ";
    }
    cout<<endl;
}

int main(){
    int n=5;
    cout<<"n= "<<endl;
    cin>>n;
    cout<<"enter elements of array: ";
    int arr[n];
    for(int i=0; i<n; i++){
        cin>>arr[i];
    }
    int D;
    cout<<"D = ";
    int K=2;

    SD(arr,n,D);
    display(arr,n);
    MD(arr,n,D);
    display(arr,n);
    DK(arr,n,K);
    display(arr,n);
    PYZ(arr,2,3);
    display(arr,n);
    R(arr,n);
    display(arr,n);
}



